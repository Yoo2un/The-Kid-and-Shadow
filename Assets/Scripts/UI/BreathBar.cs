using UnityEngine;
using UnityEngine.UI;

public class BreathBar : MonoBehaviour
{
    [SerializeField] PlayerHide playerHide;

    Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();
    }

    void Update()
    {
        slider.value = playerHide.BreathRatio;
    }
}