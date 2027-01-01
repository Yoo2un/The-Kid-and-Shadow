using UnityEngine;

public class PlayerKeys : MonoBehaviour
{
    public int Count { get; private set; }

    public void Add()
    {
        Count++;
        Debug.Log($"¿­¼è {Count}°³");
    }

    public void ResetCount()
    {
        Count = 0;
    }
}