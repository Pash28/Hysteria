using System.Collections;
using UnityEngine;

public class SimpleTimeline : MonoBehaviour
{
    public GameObject[] objects;

    
    public float[] enableTimes;

    
    public float[] disableTimes;

    void Start()
    {
        StartCoroutine(PlayTimeline());
    }

    IEnumerator PlayTimeline()
    {
        for (int i = 0; i < objects.Length; i++)
        {
            if (objects[i] == null) continue;

            
            yield return new WaitForSeconds(enableTimes[i]);
            objects[i].SetActive(true);

            
            yield return new WaitForSeconds(disableTimes[i] - enableTimes[i]);
            objects[i].SetActive(false);
        }
    }
}