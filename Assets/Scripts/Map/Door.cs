using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] PlayerKeys playerKeys;
    [SerializeField] GameObject doorLight;
    [SerializeField] int needKeys = 3;

    bool IsOpen => playerKeys.Count >= needKeys;

    void Update()
    {
        doorLight.SetActive(IsOpen);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out PlayerKeys _)) return;   // 꼬마가 아니면 무시

        if (IsOpen) Debug.Log("다음 방으로!");
        else Debug.Log("열쇠가 더 필요해");
    }
}