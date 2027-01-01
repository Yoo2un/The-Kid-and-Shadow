using UnityEngine;

public class KeyItem : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerKeys playerKeys))
        {
            playerKeys.Add();
            Destroy(gameObject);
        }
    }
}