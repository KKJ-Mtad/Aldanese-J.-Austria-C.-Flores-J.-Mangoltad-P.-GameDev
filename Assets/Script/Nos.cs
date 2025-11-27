using UnityEngine;

public class NosPickup : MonoBehaviour
{
    // This is a top-level method in the class
    private void OnTriggerEnter(Collider other)
    {
        // Check for Player
        CarMovement playerCar = other.GetComponent<CarMovement>();
        if (playerCar != null)
        {
            playerCar.AddNOSItem();
            Destroy(gameObject);
            return;
        }

        // Check for AI
        EnemyCarAI aiCar = other.GetComponent<EnemyCarAI>();
        if (aiCar != null)
        {
            aiCar.AddNOSItem();
            Destroy(gameObject);
        }
    }
}
