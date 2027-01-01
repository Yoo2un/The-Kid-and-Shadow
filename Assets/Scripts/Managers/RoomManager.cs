using UnityEngine;

public class RoomManager : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] PlayerKeys playerKeys;
    [SerializeField] KeySpawner keySpawner;
    [SerializeField] LampManager lampManager;

    public int Room { get; private set; } = 1;

    Vector3 startPosition;

    void Start()
    {
        startPosition = player.position;
    }

    public void NextRoom()
    {
        Room++;
        player.position = startPosition;   // Player를 시작 자리로
        playerKeys.ResetCount();           // 열쇠 0개로
        keySpawner.Spawn();                // 열쇠 새로 숨기기
        lampManager.Restart();             // 조명, 그림자 정리
        Debug.Log($"{Room}번 방");
    }
}