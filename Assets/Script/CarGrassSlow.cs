using UnityEngine;

public class CarGrassSlow : MonoBehaviour
{
    [Header("Normal Car Settings")]
    public float normalMaxSpeed = 20f;
    public float normalAcceleration = 10f;

    [Header("Grass Settings")]
    public float grassMaxSpeed = 8f;
    public float grassAcceleration = 4f;

    private float currentMaxSpeed;
    private float currentAcceleration;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Initialize normal values
        currentMaxSpeed = normalMaxSpeed;
        currentAcceleration = normalAcceleration;
    }

    void FixedUpdate()
    {
        // Example: forward movement using vertical input
        float moveInput = Input.GetAxis("Vertical");
        Vector3 forward = transform.forward * moveInput * currentAcceleration;

        // Apply force but limit max speed
        if (rb.velocity.magnitude < currentMaxSpeed)
        {
            rb.AddForce(forward, ForceMode.Acceleration);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Grass"))
        {
            currentMaxSpeed = grassMaxSpeed;
            currentAcceleration = grassAcceleration;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.collider.CompareTag("Grass"))
        {
            currentMaxSpeed = normalMaxSpeed;
            currentAcceleration = normalAcceleration;
        }
    }
}
