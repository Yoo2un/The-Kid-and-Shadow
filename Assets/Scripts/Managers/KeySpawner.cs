using System.Collections.Generic;
using UnityEngine;

public class KeySpawner : MonoBehaviour
{
    [SerializeField] KeyItem keyPrefab;
    [SerializeField] Transform keysParent;   // Map/Keys
    [SerializeField] Transform player;
    [SerializeField] int keyCount = 3;
    [SerializeField] float minGap = 2.5f;    // 서로 떨어질 거리
    [SerializeField] Vector2 roomHalf = new Vector2(6.5f, 4f);

    List<Vector2> used = new List<Vector2>();

    void Start()
    {
        Spawn();
    }

    public void Spawn()
    {
        used.Clear();
        used.Add(player.position);   // 플레이어 근처도 피하기

        for (int i = 0; i < keyCount; i++)
        {
            Vector2 pos = FindPosition();
            used.Add(pos);
            Instantiate(keyPrefab, pos, keyPrefab.transform.rotation, keysParent);
        }
    }

    Vector2 FindPosition()
    {
        Vector2 pos = Vector2.zero;

        for (int tries = 0; tries < 200; tries++)
        {
            pos.x = Random.Range(-roomHalf.x, roomHalf.x);
            pos.y = Random.Range(-roomHalf.y, roomHalf.y);
            if (IsGood(pos)) return pos;
        }
        return pos;
    }

    bool IsGood(Vector2 pos)
    {
        if (Physics2D.OverlapCircle(pos, 0.4f) != null) return false;

        foreach (Vector2 other in used)
            if (Vector2.Distance(pos, other) < minGap) return false;

        return true;
    }
}