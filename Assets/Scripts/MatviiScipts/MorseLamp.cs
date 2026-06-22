using UnityEngine;
using System.Collections;

public class MorseLamp : MonoBehaviour
{
    [Header("Lamp Settings")]
    public Light spotlight;          
    public float blinkInterval = 15f; 

    [Header("Morse Code Settings")]
    public float dotDuration = 0.2f;   
    public float dashDuration = 0.6f;  
    public float symbolPause = 0.2f;   
    public float letterPause = 0.6f;   

    
    private string morseSOS = "...---...";

    void Start()
    {
        if(spotlight == null)
            spotlight = GetComponent<Light>();

        if(spotlight == null)
            Debug.LogError("Spotlight не найден!");

        
        StartCoroutine(LampRoutine());
    }

    IEnumerator LampRoutine()
    {
        while(true)
        {
            
            yield return new WaitForSeconds(blinkInterval);

            
            yield return StartCoroutine(SendMorse(morseSOS));

            spotlight.enabled = true;
        }
    }

    IEnumerator SendMorse(string code)
    {
        foreach(char c in code)
        {
            if(c == '.') 
            {
                spotlight.enabled = true;
                yield return new WaitForSeconds(dotDuration);
                spotlight.enabled = false;
                yield return new WaitForSeconds(symbolPause);
            }
            else if(c == '-') 
            {
                spotlight.enabled = true;
                yield return new WaitForSeconds(dashDuration);
                spotlight.enabled = false;
                yield return new WaitForSeconds(symbolPause);
            }
        }

        
        yield return new WaitForSeconds(letterPause);
    }
}
