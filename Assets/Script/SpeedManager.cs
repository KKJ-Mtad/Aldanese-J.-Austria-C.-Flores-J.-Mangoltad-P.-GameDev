using UnityEngine;

public class SpeedManager : MonoBehaviour
{
    [Header("Car Reference")]
    public CarMovement car;        // Reference to your car script

    [Header("Needle Settings")]
    public GameObject needle;      // Needle GameObject
    public float startAngle = 218f;     // Needle rotation at 0 speed
    public float maxForwardAngle = -40f; // Needle rotation at max forward speed
    public float maxReverseAngle = 240f; // Needle rotation at max reverse speed
    [Tooltip("Higher = faster needle response")]
    public float needleSmoothSpeed = 5f;

    private float currentNeedleAngle;   // Track the needle's current angle

    void Start()
    {
        if (needle != null)
            currentNeedleAngle = startAngle;
    }

    void Update()
    {
        if (car == null || needle == null) return;

        float speed = car.CurrentSpeed; // Can be negative for reverse
        float targetAngle;

        if (speed >= 0f)
        {
            float percent = Mathf.Clamp01(speed / car.maxForwardSpeed);
            targetAngle = Mathf.Lerp(startAngle, maxForwardAngle, percent);
        }
        else
        {
            float percent = Mathf.Clamp01(-speed / car.maxReverseSpeed);
            targetAngle = Mathf.Lerp(startAngle, maxReverseAngle, percent);
        }

        // Smoothly interpolate the needle
        currentNeedleAngle = Mathf.LerpAngle(currentNeedleAngle, targetAngle, Time.deltaTime * needleSmoothSpeed);

        needle.transform.localEulerAngles = new Vector3(0, 0, currentNeedleAngle);
    }
}
