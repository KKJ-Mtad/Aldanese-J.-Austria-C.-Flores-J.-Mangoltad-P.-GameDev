using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartingBlock : MonoBehaviour
{
    public float disappearTime = 3f;

    // Start is called before the first frame update
    void Start()
    {
        // Start the coroutine to destroy the object after the specified time
        StartCoroutine(DestroyObjectAfterTime());
    }

    // Coroutine to handle the delay
    private IEnumerator DestroyObjectAfterTime()
    {
        // Wait for the specified time
        yield return new WaitForSeconds(disappearTime);

        // Destroy the object
        Destroy(gameObject);
    }
}