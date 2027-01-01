using System.Collections;
using UnityEngine;

public class LampManager : MonoBehaviour
{
    [SerializeField] Transform lampsParent; // Lights/Lamps
    [SerializeField] float restTime = 2.6f;

    Lamp[] lamps;

    private void Start()
    {
        lamps = lampsParent.GetComponentsInChildren<Lamp>();
        StartCoroutine(PickRoutine());
    }


    IEnumerator PickRoutine()
    {
        while(true)
        {
            yield return new WaitForSeconds(restTime);
            
            Lamp lamp = lamps[Random.Range(0, lamps.Length)];
            yield return StartCoroutine(lamp.LampRoutine());
        }
    }
}
