using UnityEngine;
using TMPro;

public class CarMovement : MonoBehaviour
{
    public float CurrentSpeed => currentSpeed;

    [Header("Car Settings")]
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

    [Header("Grass / Oil")]
    public float grassSpeedModifier = 0.5f; // 50% speed on grass
    public float grassTurnModifier = 0.5f;  // 50% turn on grass
    public float grassSlideFactor = 2f;     // lateral sliding multiplier
    public float oilSlickTractionModifier = 0.5f;
    public float oilSlickDuration = 2f;
    private bool isOnGrass = false;
    private bool isOnOilSlick = false;
    private float oilSlickEndTime = 0f;

    [Header("Wheels")]
    public Transform frontLeftWheel;
    public Transform frontRightWheel;
    public Transform rearLeftWheel;
    public Transform rearRightWheel;

    [Header("UI")]
    public TMP_Text nosCounterText;

    [Header("Upgrade Settings")]
    public float upgradeAccelerationBonus = 3f;
    public float upgradeMaxSpeedBonus = 10f;

    [Header("Tire Pickup")]
    public float tireEffectDuration = 3f;
    private bool ignoreGrass = false;
    private float ignoreGrassEndTime = 0f;

    private float currentSpeed = 0f;
    private float currentSteerAngle = 0f;
    private float wheelRotation = 0f;
    private float originalMaxForwardSpeed;
    private float originalTurnSpeed;

    // Smooth modifiers
    private float currentSpeedModifier = 1f;
    private float currentTurnModifier = 1f;

    public bool IsNOSActive => isNOSActive;

    // Reference to the CountdownTimer
    public CountdownTimer countdownTimer;

    void Start()
    {
        originalMaxForwardSpeed = maxForwardSpeed;
        originalTurnSpeed = turnSpeed;

        if (nosCounterText != null)
            nosCounterText.text = nosInventory.ToString();
    }

    void Update()
    {
        // --- Check if countdown is active --- 
        if (CountdownTimer.isCountdownActive)
        {
            // Skip the rest of the movement logic if countdown is active
            return;
        }

        // --- UI --- 
        if (nosCounterText != null)
            nosCounterText.text = nosInventory.ToString();

        // --- Input --- 
        bool accelerate = Input.GetKey(KeyCode.W);
        bool reverseOrBrake = Input.GetKey(KeyCode.S);
        float turnInput = Input.GetAxis("Horizontal");

        // --- Reset timers --- 
        if (isOnOilSlick && Time.time >= oilSlickEndTime) DeactivateOilSlick();
        if (isNOSActive && Time.time >= boostEndTime) DeactivateNOS();
        if (ignoreGrass && Time.time >= ignoreGrassEndTime) ignoreGrass = false;

        // --- NOS activation --- 
        if (Input.GetKeyDown(KeyCode.LeftShift) && nosInventory > 0 && !isNOSActive)
        {
            ActivateNOS();
            nosInventory--;
        }

        // --- Determine target modifiers --- 
        float targetSpeedMod = 1f;
        float targetTurnMod = 1f;

        if (isOnGrass && !ignoreGrass)
        {
            targetSpeedMod = grassSpeedModifier;
            targetTurnMod = grassTurnModifier;
        }
        if (isOnOilSlick)
        {
            targetSpeedMod *= oilSlickTractionModifier;
            targetTurnMod *= oilSlickTractionModifier;
        }

        // --- Smooth transition --- 
        currentSpeedModifier = Mathf.Lerp(currentSpeedModifier, targetSpeedMod, Time.deltaTime * 3f);
        currentTurnModifier = Mathf.Lerp(currentTurnModifier, targetTurnMod, Time.deltaTime * 3f);

        // --- Apply modified acceleration & braking --- 
        float effectiveAcceleration = acceleration * currentSpeedModifier;
        float effectiveBrake = brakeForce * currentSpeedModifier;
        float effectiveDecel = deceleration * currentSpeedModifier;

        if (accelerate)
            currentSpeed += effectiveAcceleration * Time.deltaTime;
        else if (reverseOrBrake)
        {
            if (currentSpeed > 0.5f)
                currentSpeed -= effectiveBrake * Time.deltaTime;
            else
                currentSpeed -= effectiveAcceleration * Time.deltaTime;
        }
        else
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0, effectiveDecel * Time.deltaTime);

        // --- Apply modifiers to max speed & turning --- 
        float currentMaxSpeed = (isNOSActive ? originalMaxForwardSpeed * nosMultiplier : originalMaxForwardSpeed) * currentSpeedModifier;
        float effectiveTurnSpeed = originalTurnSpeed * currentTurnModifier;

        // Clamp speed based on modified max speed
        currentSpeed = Mathf.Clamp(currentSpeed, -maxReverseSpeed, currentMaxSpeed);

        // --- Turning --- 
        if (Mathf.Abs(currentSpeed) > 0.1f)
        {
            float speedFactor = Mathf.Clamp01(Mathf.Abs(currentSpeed) / currentMaxSpeed);
            float turnAmount = turnInput * effectiveTurnSpeed * speedFactor * Time.deltaTime * Mathf.Sign(currentSpeed);
            transform.Rotate(Vector3.up, turnAmount);
        }

        // --- Sideways sliding on grass --- 
        if (isOnGrass && !ignoreGrass)
        {
            float slideAmount = turnInput * grassSlideFactor * Time.deltaTime;
            transform.Translate(Vector3.right * slideAmount, Space.World);
        }

        // --- Movement forward --- 
        transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);

        // --- Wheels --- 
        currentSteerAngle = turnInput * maxSteerAngle;
        float distanceMoved = currentSpeed * Time.deltaTime;
        float wheelCircumference = 2 * Mathf.PI * 0.35f;
        wheelRotation += (distanceMoved / wheelCircumference) * 360f;

        if (frontLeftWheel) frontLeftWheel.localRotation = Quaternion.Euler(wheelRotation, currentSteerAngle, 0);
        if (frontRightWheel) frontRightWheel.localRotation = Quaternion.Euler(wheelRotation, currentSteerAngle, 0);
        if (rearLeftWheel) rearLeftWheel.localRotation = Quaternion.Euler(wheelRotation, 0, 0);
        if (rearRightWheel) rearRightWheel.localRotation = Quaternion.Euler(wheelRotation, 0, 0);
    }

    // ---------- NOS ---------- 
    private void ActivateNOS()
    {
        isNOSActive = true;
        boostEndTime = Time.time + boostDuration;
    }

    private void DeactivateNOS()
    {
        isNOSActive = false;
    }

    public void AddNOSItem()
    {
        nosInventory++;
    }

    // ---------- Grass & Oil ---------- 
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Grass"))
            isOnGrass = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Grass"))
            isOnGrass = false;
    }

    public void ActivateOilSlick()
    {
        isOnOilSlick = true;
        oilSlickEndTime = Time.time + oilSlickDuration;
    }

    public void DeactivateOilSlick()
    {
        isOnOilSlick = false;
    }

    // ---------- Tool Pickup ---------- 
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Tool"))
        {
            ApplyToolUpgrade();
            Destroy(other.gameObject);
        }

        if (other.CompareTag("Tire"))
        {
            ignoreGrass = true;
            ignoreGrassEndTime = Time.time + tireEffectDuration;
            Destroy(other.gameObject);
            Debug.Log("Tire collected → Grass effect ignored for " + tireEffectDuration + " seconds.");
        }
    }

    private void ApplyToolUpgrade()
    {
        acceleration += upgradeAccelerationBonus;
        maxForwardSpeed += upgradeMaxSpeedBonus;
        originalMaxForwardSpeed = maxForwardSpeed;
        Debug.Log("Tool collected → Car upgraded!");
    }
}
