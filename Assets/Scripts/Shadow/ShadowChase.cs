using UnityEngine;

public class ShadowChase : MonoBehaviour
{
    [SerializeField] float speed = 3.25f;
    
    [SerializeField] float wiggleAngle = 55f;     // 좌우로 꺾이는 최대 각도
    [SerializeField] float wiggleSpeed = 4f;      // 구불거리는 빠르기
    [SerializeField] float closeDistance = 1.5f;  // 이 안에서는 덜 휘고 덮침

    [SerializeField] float catchDistance = 0.37f;
    
    float time;
    ShadowBody body;
    Transform target;
    PlayerHide playerHide;
    private void Awake()
    {
        body = GetComponent<ShadowBody>();
    }

    public void Init(Transform player)
    {
        target = player;

        time = Random.Range(0f, 10f);

        playerHide = player.GetComponent<PlayerHide>();
    }

    private void Update()
    {
        if (target == null) return;

        Vector2 toTarget = target.position - transform.position;
        Vector2 dir = toTarget.normalized;

        time += Time.deltaTime * wiggleSpeed;
        float near = Mathf.Clamp01(toTarget.magnitude / closeDistance); // 멀리 있으면 1, 가까울수록 0에 가까워짐 그래서 코앞에서는 거의 안 휨 곧장 덮침
        float angle = Mathf.Sin(time) * wiggleAngle * near; // 구불거림을 위해서 사인함수 좌우 55도 사이를 오가면서 구불거림
        dir = Quaternion.Euler(0, 0, angle) * dir;

        transform.position += (Vector3)(dir * speed * Time.deltaTime);

        if (!playerHide.IsHiding && body.IsTouching(target.position, catchDistance))
        {
            Debug.Log("잡혔다!");
            Time.timeScale = 0f;
            enabled = false;
        }
    }
}
