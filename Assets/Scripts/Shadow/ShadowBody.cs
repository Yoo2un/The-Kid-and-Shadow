using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent (typeof(LineRenderer))]
public class ShadowBody : MonoBehaviour
{
    [SerializeField] float pointGap = 0.1f;   // 몸 간격
    [SerializeField] int maxPoints = 40;      // 최대 개수 (0.1 x 40 = 약 4칸)
    [SerializeField] float headWidth = 0.45f;
    [SerializeField] float tailWidth = 0.05f;

    [SerializeField] Light2D[] bodyLights;
    [SerializeField] int lightGap = 12;

    List<Vector3> points = new List<Vector3>();
    LineRenderer line;

    private void Awake()
    {
        line = GetComponent<LineRenderer>();
        SpriteRenderer head = GetComponent<SpriteRenderer>();

        line.sharedMaterial = head.sharedMaterial;
        line.startColor = line.endColor = head.color;
        line.sortingOrder = head.sortingOrder;

        line.startWidth = headWidth;
        line.endWidth = tailWidth;
        line.numCornerVertices = 5;   // 꺾이는 곳 둥글게(0이면 각진 모서리에 가까움)
        line.numCapVertices = 5;      // 끝부분 둥글게

        points.Add(transform.position);
    }

    private void LateUpdate()
    {
        // 0.1칸 이상 움직였으면 몸통 떨어뜨리기
        if (Vector2.Distance(points[0], transform.position) >= pointGap)
        {
            points.Insert(0, transform.position);
            if (points.Count > maxPoints)
                points.RemoveAt(points.Count - 1);
        }

        line.positionCount = points.Count + 1;
        line.SetPosition(0, transform.position);
        for (int i = 0; i < points.Count; i++)
        {
            line.SetPosition(i + 1, points[i]);
        }

        MoveLights();
    }

    public bool IsTouching(Vector2 position, float distance)
    {
        foreach(Vector3 point in points)
        {
            if (Vector2.Distance(point, position) < distance)
                return true;
        }

        return false;
    }

    void MoveLights()
    {
        for (int i = 0; i < bodyLights.Length; i++)
        {
            int index = (i + 1) * lightGap;
            bool hasPoint = index < points.Count;

            bodyLights[i].enabled = hasPoint;
            if (hasPoint)
                bodyLights[i].transform.position = points[index];
        }
    }
}
