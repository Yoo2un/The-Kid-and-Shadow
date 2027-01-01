using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class Lamp : MonoBehaviour
{
    [SerializeField] Light2D lampLight;
    [SerializeField] int blinkCount = 7;
    [SerializeField] float blinkGap = 0.2f;
    [SerializeField] float onTime = 4.6f;

    private void Start()
    {
        lampLight.enabled = false;
        StartCoroutine(LampRoutine());
    }

    IEnumerator LampRoutine()
    {
        yield return new WaitForSeconds(2f); //2√  Ω¨∞Ì

        for (int i = 0; i  < blinkCount; i++) //7π¯¿Ã∏È (ƒ‘,≤˚,ƒ‘,≤˚,ƒ‘,≤˚,ƒ‘)
        {
            lampLight.enabled = !lampLight.enabled;
            yield return new WaitForSeconds(blinkGap); //0.2√  ∞£∞›¿∏∑Œ ±Ù∫˝
        }

        lampLight.enabled = true; //¥Ÿ ±Ù∫˝¿Ã∞Ì π´¡∂∞« ≈∞±‚(»¶ºˆ∏È πˆ±◊!)
        yield return new WaitForSeconds(onTime); //±◊∏≤¿⁄∞° ¬—æ∆ø¿¥¬ µøæ» ƒ—¡Æ ¿÷æÓæﬂµ !
        lampLight.enabled = false; // ¥Ÿ «ﬂ¿∏∏È ¥ŸΩ√ ¡∂∏Ì ≤Ù±‚
    }
}
