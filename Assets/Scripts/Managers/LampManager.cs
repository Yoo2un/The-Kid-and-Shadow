using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public class LampManager : MonoBehaviour
{
    [SerializeField] Transform lampsParent; // Lights/Lamps
    [SerializeField] Transform player;
    [SerializeField] float restTime = 2.6f;
    [SerializeField] float maxDistance = 7f;
    [SerializeField] float minDistance = 2.5f;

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

            Lamp lamp = PickLamp();
            if (lamp == null) continue;
            yield return StartCoroutine(lamp.LampRoutine(player));
        }
    }

    Lamp PickLamp()
    {
        List<Lamp> candidates = new List<Lamp>();

        foreach (Lamp lamp in lamps)
        {
            float distance = Vector2.Distance(lamp.transform.position, player.position);
            if(distance > minDistance && distance < maxDistance)
                candidates.Add(lamp);
        }

        if (candidates.Count == 0) return null;

        return candidates[Random.Range(0, candidates.Count)];
    }

    public void Restart()
    {
        StopAllCoroutines();
        foreach (Lamp lamp in lamps) lamp.TurnOff();
        StartCoroutine(PickRoutine());
    }
}
