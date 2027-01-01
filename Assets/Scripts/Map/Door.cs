using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] PlayerKeys playerKeys;
    [SerializeField] GameObject doorLight;
    [SerializeField] RoomManager roomManager;
    [SerializeField] int needKeys = 3;
    [SerializeField] Color closedColor = new Color(0.36f, 0.18f, 0.11f);   // 어두운 갈색
    [SerializeField] Color openColor = new Color(1f, 0.95f, 0.66f);        // 연노랑

    SpriteRenderer sprite;

    bool IsOpen => playerKeys.Count >= needKeys;

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        sprite.color = IsOpen ? openColor : closedColor;
        doorLight.SetActive(IsOpen);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out PlayerKeys _)) return;

        if (IsOpen) roomManager.NextRoom();
        else Debug.Log("열쇠가 더 필요해");
    }
}