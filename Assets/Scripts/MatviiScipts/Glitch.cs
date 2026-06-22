using UnityEngine;
using System.Collections;

public class GlitchEffect : MonoBehaviour
{
    public float glitchDuration = 0.1f;  
    public float glitchInterval = 2f;     

    public float positionIntensity = 0.2f; 
    public float scaleIntensity = 0.1f;    

    private Vector3 originalPosition;
    private Vector3 originalScale;
    private Renderer rend;

    void Start()
    {
        originalPosition = transform.localPosition;
        originalScale = transform.localScale;
        rend = GetComponent<Renderer>();

        StartCoroutine(GlitchLoop());
    }

    IEnumerator GlitchLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(0.5f, glitchInterval));
            yield return StartCoroutine(DoGlitch());
        }
    }

    IEnumerator DoGlitch()
    {
        float timer = 0f;

        while (timer < glitchDuration)
        {
            
            if (rend != null)
                rend.enabled = Random.value > 0.5f;

            
            transform.localPosition = originalPosition + new Vector3(
                Random.Range(-positionIntensity, positionIntensity),
                Random.Range(-positionIntensity, positionIntensity),
                Random.Range(-positionIntensity, positionIntensity)
            );

            
            transform.localScale = originalScale + Vector3.one * Random.Range(-scaleIntensity, scaleIntensity);

            timer += Time.deltaTime;
            yield return null;
        }

        
        if (rend != null)
            rend.enabled = true;

        transform.localPosition = originalPosition;
        transform.localScale = originalScale;
    }
}