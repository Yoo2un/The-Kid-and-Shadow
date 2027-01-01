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
        for (int i = 0; i  < blinkCount; i++) //7번이면 (켬,끔,켬,끔,켬,끔,켬)
        {
            lampLight.enabled = !lampLight.enabled;
            yield return new WaitForSeconds(blinkGap); //0.2초 간격으로 깜빡
        }

        lampLight.enabled = true; //다 깜빡이고 무조건 키기(홀수면 버그!)

        ShadowChase shadow = Instantiate(shadowPrefab, transform.position, Quaternion.identity); //Quaternion.identity: 별도의 회전값 안 줌
        shadow.Init(player);
        
        yield return new WaitForSeconds(onTime); //그림자가 쫓아오는 동안 켜져 있어야됨!
        
        lampLight.enabled = false; // 다 했으면 다시 조명 끄기
    
        Destroy(shadow.gameObject);

        //Destroy(shadow): 스크립트만 떼어내. 까만 동그라미는 그대로 남아서 그 자리에 멈춰 있어.
        //Destroy(shadow.gameObject): 이 스크립트가 붙어 있는 오브젝트를 통째로 없애.
    }
}
