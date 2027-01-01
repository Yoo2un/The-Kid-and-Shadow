using UnityEngine;

public class ShadowChase : MonoBehaviour
{
    [SerializeField] float speed = 3.25f;
    
    [SerializeField] float wiggleAngle = 55f;     // 좌우로 꺾이는 최대 각도
    [SerializeField] float wiggleSpeed = 4f;      // 구불거리는 빠르기
    [SerializeField] float closeDistance = 1.5f;  // 이 안에서는 덜 휘고 덮침

    [SerializeField] float catchDistance = 0.37f;

    [SerializeField] float searchRadius = 2.2f;       // 플레이어 주변 몇 칸까지 뒤질지
    [SerializeField] float searchSpeedRate = 0.55f;   // 뒤질 때는 느리게 (55%)

    Vector2 goal;   // 지금 가려는 곳

    float time;
    ShadowBody body;
    Transform target;
    PlayerHide playerHide;

    bool searching;   // 도착해서 뒤지는 중인지

    private void Awake()
    {
        body = GetComponent<ShadowBody>();
    }

    public void Init(Transform player)
    {
        target = player;
        goal = player.position;

        time = Random.Range(0f, 10f);

        playerHide = player.GetComponent<PlayerHide>();
    }

    private void Update()
    {
        if (target == null) return;

        UpdateGoal();
        float nowSpeed = searching ? speed * searchSpeedRate : speed;

        Vector2 toGoal = goal - (Vector2)transform.position;
        Vector2 dir = toGoal.normalized;

        time += Time.deltaTime * wiggleSpeed;
        float near = Mathf.Clamp01(toGoal.magnitude / closeDistance);
        float angle = Mathf.Sin(time) * wiggleAngle * near;
        dir = Quaternion.Euler(0, 0, angle) * dir;

        transform.position += (Vector3)(dir * nowSpeed * Time.deltaTime);

        if (!playerHide.IsHiding && body.IsTouching(target.position, catchDistance))
        {
            Debug.Log("잡혔다!");
            Time.timeScale = 0f;
            enabled = false;
        }
    }

    void UpdateGoal()
    {
        if (!playerHide.IsHiding)
        {
            searching = false;
            goal = target.position;   // 보이면 플레이어한테로
            return;
        }

        // 숨었으면, 도착할 때마다 근처의 다른 곳으로
        if (Vector2.Distance(transform.position, goal) < 0.2f)
        {
            searching = true;
            goal = (Vector2)target.position + Random.insideUnitCircle * searchRadius;
        }
    }
}
