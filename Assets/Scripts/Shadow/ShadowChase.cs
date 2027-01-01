using UnityEngine;

public class ShadowChase : MonoBehaviour
{
    [SerializeField] float speed = 3.25f;

    Transform target;

    public void Init(Transform player)
    {
        target = player;
    }

    private void Update()
    {
        if (target == null) return;

        Vector2 dir = (target.position - transform.position).normalized;
        transform.position += (Vector3)(dir * speed * Time.deltaTime);
    }
}
