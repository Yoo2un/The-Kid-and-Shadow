using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHide : MonoBehaviour
{
    [SerializeField] GameObject hideBox;

    [SerializeField] float maxBreath = 4f;         // 숨 최대치(초)
    [SerializeField] float recoverTime = 5f;       // 0에서 다 찰 때까지(초)
    [SerializeField] float minBreathToHide = 1f;   // 다시 숨으려면 필요한 숨
    [SerializeField] float breath;                 // 지금 숨

    bool exhausted;   // 숨이 차서 못 숨는 상태

    public bool IsHiding { get; private set; }
    public float BreathRatio => breath / maxBreath;

    void Awake()
    {
        breath = maxBreath;
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        bool pressing = Keyboard.current.spaceKey.isPressed;

        // 손을 뗐을 때, 숨이 모자라면 못 숨는 상태
        if (!pressing) exhausted = breath < minBreathToHide;

        IsHiding = pressing && !exhausted;

        if (IsHiding)
        {
            breath -= Time.deltaTime;              // 닳기
            if (breath <= 0f)
            {
                exhausted = true;                  // 숨 다 씀
                IsHiding = false;                  // 상자 벗겨짐
            }
        }
        else
        {
            breath += maxBreath / recoverTime * Time.deltaTime;   // 충전
        }

        breath = Mathf.Clamp(breath, 0f, maxBreath);
        hideBox.SetActive(IsHiding);
    }
}