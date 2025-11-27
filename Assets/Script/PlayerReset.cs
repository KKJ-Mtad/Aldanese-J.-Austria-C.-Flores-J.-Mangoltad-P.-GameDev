using System.Collections;
using UnityEngine;

public class PlayerReset : MonoBehaviour
{
    public float minTiltAngle = 90f;  // Minimum tilt angle to trigger the reset (e.g., when the car tilts past 90 degrees)
    public float maxTiltAngle = 180f; // Maximum tilt angle for reset (e.g., when the car is fully upside down)
    public float resetDelay = 1f;     // Optional delay before reset (seconds)
    public float safePositionUpdateInterval = 2f; // How often to update the safe position (in seconds)

    private Vector3 lastSafePosition;
    private Quaternion lastSafeRotation;

    private bool isResetting = false;
    private bool isUpdatingSafePosition = false;

    private Rigidbody rb;

    void Start()
    {
        // Store the initial position and rotation as the "last safe position"
        lastSafePosition = transform.position;
        lastSafeRotation = transform.rotation;

        // Get the Rigidbody component to modify velocity
        rb = GetComponent<Rigidbody>();

        // Start a coroutine to update the safe position every `safePositionUpdateInterval` seconds
        StartCoroutine(UpdateSafePositionRoutine());
    }

    void Update()
    {
        // Get the absolute tilt angles of the car along the X and Z axes
        float tiltAngleX = Mathf.Abs(transform.rotation.eulerAngles.x);
        float tiltAngleZ = Mathf.Abs(transform.rotation.eulerAngles.z);

        // Normalize the angles to be within 0-180 degrees
        if (tiltAngleX > 180f) tiltAngleX -= 360f;
        if (tiltAngleZ > 180f) tiltAngleZ -= 360f;
        tiltAngleX = Mathf.Abs(tiltAngleX);
        tiltAngleZ = Mathf.Abs(tiltAngleZ);

        // Check if either tilt exceeds the specified angle (between 90 and 180 degrees)
        if ((tiltAngleX >= minTiltAngle && tiltAngleX <= maxTiltAngle ||
             tiltAngleZ >= minTiltAngle && tiltAngleZ <= maxTiltAngle) && !isResetting)
        {
            // If the car is in a bad state (tipped over), reset it to the last valid position
            StartCoroutine(ResetCarPosition());
        }
    }

    // Coroutine to update the safe position periodically
    IEnumerator UpdateSafePositionRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(safePositionUpdateInterval);

            // Only update the safe position if the car is upright (not tilted past the threshold)
            if (IsCarUpright())
            {
                UpdateSafePosition(transform.position, transform.rotation);
            }
        }
    }

    // Method to check if the car is upright (not tilted beyond the threshold)
    bool IsCarUpright()
    {
        float tiltAngleX = Mathf.Abs(transform.rotation.eulerAngles.x);
        float tiltAngleZ = Mathf.Abs(transform.rotation.eulerAngles.z);

        if ((tiltAngleX < minTiltAngle || tiltAngleX > maxTiltAngle) &&
            (tiltAngleZ < minTiltAngle || tiltAngleZ > maxTiltAngle))
        {
            return true; // Car is upright
        }
        return false; // Car is tilted/rolled over
    }

    // Reset the car's position and rotation to the "safe" values
    IEnumerator ResetCarPosition()
    {
        isResetting = true;

        // Wait for a brief moment before resetting to allow for smooth recovery
        yield return new WaitForSeconds(resetDelay);

        // Reset the car's position to the last valid position
        transform.position = lastSafePosition;

        // Ensure the car is upright by setting its rotation to a "safe" upright orientation
        transform.rotation = Quaternion.Euler(0f, transform.rotation.eulerAngles.y, 0f); // Reset to upright position

        // Zero out the velocity to stop any unintended motion
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero; // Zero angular velocity to stop rotation
        }

        isResetting = false;
    }

    // Manually update the safe position when necessary
    public void UpdateSafePosition(Vector3 newPosition, Quaternion newRotation)
    {
        lastSafePosition = newPosition;
        lastSafeRotation = newRotation;
    }
}
