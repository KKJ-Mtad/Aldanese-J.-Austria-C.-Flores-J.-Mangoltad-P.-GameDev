using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform playerCar;
    public Vector3 baseOffset = new Vector3(0, 5, -10); // normal camera offset
    public float smoothSpeed = 0.125f;
    public float rotationSmoothSpeed = 5f;
    public float sideOffsetAmount = 3f;
    public float sideSmoothSpeed = 2f;

    public float lookBackDistance = 10f; // distance behind car when looking back
    public float lookBackHeight = 5f;    // height above car when looking back
    public float lookBackAngle = 180f;   // rotation angle when looking back

    private Vector3 currentVelocity;
    private Vector3 currentOffset;

    void Start()
    {
        currentOffset = baseOffset;
    }

    void LateUpdate()
    {
        if (playerCar == null) return;

        float horizontalInput = Input.GetAxis("Horizontal");

        // side offset for normal follow
        Vector3 targetOffset = baseOffset + playerCar.right * horizontalInput * sideOffsetAmount;
        currentOffset = Vector3.Lerp(currentOffset, targetOffset, Time.deltaTime * sideSmoothSpeed);

        Vector3 desiredPosition;
        bool lookBack = Input.GetKey(KeyCode.C);

        if (lookBack)
        {
            // Rotate camera behind car around a circle
            Quaternion rotation = Quaternion.Euler(0, lookBackAngle, 0) * playerCar.rotation;
            desiredPosition = playerCar.position + rotation * new Vector3(0, lookBackHeight, -lookBackDistance);
        }
        else
        {
            // normal follow
            desiredPosition = playerCar.position + playerCar.rotation * currentOffset;
        }

        // Smoothly move camera
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref currentVelocity, smoothSpeed);

        // Smoothly rotate camera to look at the car
        Quaternion targetRotation = Quaternion.LookRotation(playerCar.position - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSmoothSpeed * Time.deltaTime);
    }
}
