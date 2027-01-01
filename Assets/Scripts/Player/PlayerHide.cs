using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHide : MonoBehaviour
{
    [SerializeField] GameObject hideBox;

    public bool IsHiding { get; private set; }

    void Update()
    {
        if (Keyboard.current == null) return;

        IsHiding = Keyboard.current.spaceKey.isPressed;
        hideBox.SetActive(IsHiding);
    }
}