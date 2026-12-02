using UnityEngine;

public sealed class WasteCollector : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Waste detected: " + other.name);

        if (other.CompareTag("Player"))
        {
            Debug.Log("Waste collected!");
            Destroy(gameObject);
        }
    }
}
