using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Lamp : MonoBehaviour
{
    [SerializeField] Light2D lampLight;
    [SerializeField] ShadowChase shadowPrefab;
    [SerializeField] int blinkCount = 7;
    [SerializeField] float blinkGap = 0.2f;
    [SerializeField] float onTime = 4.6f;

    ShadowChase shadow;

    void Awake()
    {
        lampLight.enabled = false;
    }

    public IEnumerator LampRoutine(Transform player)
    {
        for (int i = 0; i < blinkCount; i++)
        {
            lampLight.enabled = !lampLight.enabled;
            yield return new WaitForSeconds(blinkGap);
        }

        lampLight.enabled = true;
        shadow = Instantiate(shadowPrefab, transform.position, Quaternion.identity);
        shadow.Init(player);

        yield return new WaitForSeconds(onTime);
        TurnOff();
    }

    public void TurnOff()
    {
        lampLight.enabled = false;
        if (shadow != null) Destroy(shadow.gameObject);
    }
}