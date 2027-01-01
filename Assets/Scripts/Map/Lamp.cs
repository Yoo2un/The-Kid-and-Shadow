using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class Lamp : MonoBehaviour
{
    [SerializeField] Light2D lampLight;
    [SerializeField] int blinkCount = 7;
    [SerializeField] float blinkGap = 0.2f;
    [SerializeField] float onTime = 4.6f;

    [SerializeField] ShadowChase shadowPrefab;

    void Awake()
    {
        lampLight.enabled = false;
    }

    public IEnumerator LampRoutine(Transform player)
    {
        for (int i = 0; i  < blinkCount; i++) //7¹øÀÌ¸é (ÄÔ,²û,ÄÔ,²û,ÄÔ,²û,ÄÔ)
        {
            lampLight.enabled = !lampLight.enabled;
            yield return new WaitForSeconds(blinkGap); //0.2ÃÊ °£°ÝÀ¸·Î ±ôºý
        }

        lampLight.enabled = true; //´Ù ±ôºýÀÌ°í ¹«Á¶°Ç Å°±â(È¦¼ö¸é ¹ö±×!)

        ShadowChase shadow = Instantiate(shadowPrefab, transform.position, Quaternion.identity); //Quaternion.identity: º°µµÀÇ È¸Àü°ª ¾È ÁÜ
        shadow.Init(player);
        
        yield return new WaitForSeconds(onTime); //±×¸²ÀÚ°¡ ÂÑ¾Æ¿À´Â µ¿¾È ÄÑÁ® ÀÖ¾î¾ßµÊ!
        
        lampLight.enabled = false; // ´Ù ÇßÀ¸¸é ´Ù½Ã Á¶¸í ²ô±â
    
        Destroy(shadow.gameObject);
    }
}
