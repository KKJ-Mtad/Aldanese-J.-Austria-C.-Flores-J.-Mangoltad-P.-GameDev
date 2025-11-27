using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OilSlick : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Check for Player
        CarMovement playerCar = other.GetComponent<CarMovement>();
        if (playerCar != null)
        {
            playerCar.ActivateOilSlick();
            Destroy(gameObject);  // Destroy the oil slick after collision
        }

       
    }
}
