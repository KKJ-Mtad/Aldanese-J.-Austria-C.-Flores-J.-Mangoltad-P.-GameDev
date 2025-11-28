using UnityEngine;

public class EnemyCarAI : MonoBehaviour
{
    [Header("Car Settings (same as player)")]
    public float acceleration = 5f;
    public float deceleration = 5f;
    public float brakeForce = 15f;
    public float maxForwardSpeed = 20f;
    public float maxReverseSpeed = 8f;
    public float turnSpeed = 50f;
    public float maxSteerAngle = 30f;

    [Header("NOS Settings")]
    public float nosMultiplier = 1.5f;
    public float boostDuration = 3f;
    private bool isNOSActive = false;
    private float boostEndTime = 0f;
    private int nosInventory = 0;

    [Header("Wheels")]
    public Transform frontLeftWheel;
    public Transform frontRightWheel;
    public Transform rearLeftWheel;
    public Transform rearRightWheel;

    [Header("AI Waypoint System")]
    public Transform waypointParent;
    public float waypointReachDistance = 3f;
    public float steeringSensitivity = 2f;

    [Header("Upgrade Settings")]
    public float upgradeAccelerationBonus = 3f;
    public float upgradeMaxSpeedBonus = 10f;

    private Transform[] waypoints;
    private int currentWaypoint = 0;

    private float currentSpeed = 0f;
    private float currentSteerAngle = 0f;
    private float wheelRotation = 0f;
    private float originalMaxForwardSpeed;

    // Reference to the countdown timer
    public CountdownTimer countdownTimer;

    void Start()
    {
        originalMaxForwardSpeed = maxForwardSpeed;

        // Load waypoints
        int count = waypointParent.childCount;
        waypoints = new Transform[count];
        for (int i = 0; i < count; i++)
            waypoints[i] = waypointParent.GetChild(i);
    }

    void Update()
    {
        // If countdown is active, stop AI movement
        if (CountdownTimer.isCountdownActive)
        {
            return; // Skip the rest of the update logic
        }

        if (waypoints.Length == 0) return;

        Transform target = waypoints[currentWaypoint];
        Vector3 localTarget = transform.InverseTransformPoint(target.position);

        // AI logic
        bool accelerate = true;
        bool reverseOrBrake = localTarget.z < 0;

        float turnInput = Mathf.Clamp(localTarget.x / (Mathf.Abs(localTarget.z) + 0.1f), -1f, 1f);
        turnInput *= steeringSensitivity;

        if (accelerate && !reverseOrBrake)
        {
            currentSpeed += acceleration * Time.deltaTime;
        }
        else if (reverseOrBrake)
        {
            if (currentSpeed > 0.5f)
                currentSpeed -= brakeForce * Time.deltaTime;
            else
                currentSpeed -= acceleration * Time.deltaTime;
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0, deceleration * Time.deltaTime);
        }

        float currentMaxSpeed = isNOSActive ? originalMaxForwardSpeed * nosMultiplier : originalMaxForwardSpeed;
        currentSpeed = Mathf.Clamp(currentSpeed, -maxReverseSpeed, currentMaxSpeed);

        if (isNOSActive && Time.time >= boostEndTime)
            DeactivateNOS();

        // Steering
        if (Mathf.Abs(currentSpeed) > 0.1f)
        {
            float speedFactor = Mathf.Clamp01(Mathf.Abs(currentSpeed) / originalMaxForwardSpeed);
            float turn = turnInput * turnSpeed * speedFactor * Time.deltaTime * Mathf.Sign(currentSpeed);
            transform.Rotate(Vector3.up * turn);
        }

        transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);

        // Wheels
        currentSteerAngle = turnInput * maxSteerAngle;
        float distanceMoved = currentSpeed * Time.deltaTime;
        float wheelCircumference = 2 * Mathf.PI * 0.35f;
        wheelRotation += (distanceMoved / wheelCircumference) * 360f;

        if (frontLeftWheel != null)
            frontLeftWheel.localRotation = Quaternion.Euler(wheelRotation, currentSteerAngle, 0);
        if (frontRightWheel != null)
            frontRightWheel.localRotation = Quaternion.Euler(wheelRotation, currentSteerAngle, 0);
        if (rearLeftWheel != null)
            rearLeftWheel.localRotation = Quaternion.Euler(wheelRotation, 0, 0);
        if (rearRightWheel != null)
            rearRightWheel.localRotation = Quaternion.Euler(wheelRotation, 0, 0);

        // Waypoint switching
        float dist = Vector3.Distance(transform.position, target.position);
        if (dist < waypointReachDistance)
        {
            currentWaypoint++;
            if (currentWaypoint >= waypoints.Length)
                currentWaypoint = 0;
        }
    }

    // 🔥 NOS pickup
    public void AddNOSItem()
    {
        nosInventory++;
        Debug.Log(name + " picked up NOS! Total: " + nosInventory);

        if (!isNOSActive)
        {
            ActivateNOS();
            nosInventory--;
        }
    }

    public void ActivateNOS()
    {
        isNOSActive = true;
        boostEndTime = Time.time + boostDuration;
        Debug.Log(name + " NOS Activated!");
    }

    public void DeactivateNOS()
    {
        isNOSActive = false;
        Debug.Log(name + " NOS Deactivated.");
    }

    // 🔥 TOOL pickup (same as player)
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Tool"))
        {
            ApplyToolUpgrade();
            Destroy(other.gameObject);
        }

        // If enemy car bumps into a tire, destroy it
        if (other.CompareTag("Tire"))
        {
            Destroy(other.gameObject);
            Debug.Log(name + " bumped into a tire and destroyed it!");
        }
    }

    // 🔥 Upgrade method
    private void ApplyToolUpgrade()
    {
        acceleration += upgradeAccelerationBonus;
        maxForwardSpeed += upgradeMaxSpeedBonus;
        originalMaxForwardSpeed = maxForwardSpeed;

        Debug.Log(name + " picked up TOOL → AI upgraded!");
    }
}
