using UnityEngine;

public class AICarMovement : MonoBehaviour
{
    [Header("Car Settings")]
    public float acceleration = 5f;
    public float deceleration = 5f;
    public float brakeForce = 15f;
    public float maxForwardSpeed = 20f;
    public float maxReverseSpeed = 8f;
    public float turnSpeed = 50f;
    public float maxSteerAngle = 30f;

    [Header("Drift Settings")]
    public float driftTurnMultiplier = 2f;
    public float driftFriction = 0.95f;
    public ParticleSystem driftEffect;

    [Header("Wheels")]
    public Transform frontLeftWheel;
    public Transform frontRightWheel;
    public Transform rearLeftWheel;
    public Transform rearRightWheel;

    [Header("AI Settings")]
    public Transform[] waypoints;
    public float waypointThreshold = 1f;

    private float currentSpeed = 0f;
    private float currentSteerAngle = 0f;
    private float wheelRotation = 0f;
   
    // AI variables
    private int currentWaypoint = 0;
    private float aiAccelerateInput = 0f; // 0..1 forward, -1 reverse
    private float aiTurnInput = 0f;       // -1..1 left/right
    private bool aiDrift = false;

    void Update()
    {
        // === Update AI Inputs ===
        UpdateAI();

        bool accelerate = aiAccelerateInput > 0.1f;
        bool reverseOrBrake = aiAccelerateInput < -0.1f;
        bool drift = aiDrift;
        float turnInput = aiTurnInput;

        // === Acceleration / Brake / Reverse Logic ===
        if (accelerate)
        {
            currentSpeed += acceleration * Time.deltaTime;
        }
        else if (reverseOrBrake)
        {
            if (currentSpeed > 0.5f)
                currentSpeed -= brakeForce * Time.deltaTime;
            else
                currentSpeed -= acceleration * Time.deltaTime; // reverse
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0, deceleration * Time.deltaTime);
        }

        // Clamp speed
        currentSpeed = Mathf.Clamp(currentSpeed, -maxReverseSpeed, maxForwardSpeed);

        // === Drift logic ===
       

        // === Visual Tire Steering ===
        currentSteerAngle = turnInput * maxSteerAngle;

        // === Wheel Rolling Animation ===
        float distanceMoved = currentSpeed * Time.deltaTime;
        float wheelRadius = 0.35f;
        float wheelCircumference = 2 * Mathf.PI * wheelRadius;
        float rotationAmount = (distanceMoved / wheelCircumference) * 360f;
        wheelRotation += rotationAmount;

        if (frontLeftWheel != null)
            frontLeftWheel.localRotation = Quaternion.Euler(wheelRotation, currentSteerAngle, 0);
        if (frontRightWheel != null)
            frontRightWheel.localRotation = Quaternion.Euler(wheelRotation, currentSteerAngle, 0);
        if (rearLeftWheel != null)
            rearLeftWheel.localRotation = Quaternion.Euler(wheelRotation, 0, 0);
        if (rearRightWheel != null)
            rearRightWheel.localRotation = Quaternion.Euler(wheelRotation, 0, 0);
    }

    // === Simple AI Logic ===
    private void UpdateAI()
    {
        if (waypoints.Length == 0) return;

        Vector3 targetDir = waypoints[currentWaypoint].position - transform.position;
        float angleToTarget = Vector3.SignedAngle(transform.forward, targetDir, Vector3.up);

        aiTurnInput = Mathf.Clamp(angleToTarget / 45f, -1f, 1f);
        aiAccelerateInput = targetDir.magnitude > waypointThreshold ? 1f : 0f;

        aiDrift = Mathf.Abs(angleToTarget) > 30f && currentSpeed > 5f;

        if (targetDir.magnitude < waypointThreshold)
            currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
    }
}
