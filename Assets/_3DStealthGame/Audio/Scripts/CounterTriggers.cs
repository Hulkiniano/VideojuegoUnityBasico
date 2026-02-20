using UnityEngine;

public class DestroyFlowers : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("fantasma"))
        {
            Destroy(other.gameObject);
        }
    }
}

