using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    public float shakeAmount = 0.3f;
    public float shakeDuration = 0.15f;

    void Start()
    {
        StartCoroutine(Shake());
    }

    IEnumerator Shake()
    {
        Vector3 originalPos = transform.localPosition;
        float t = 0f;

        while (t < shakeDuration)
        {
            t += Time.deltaTime;
            transform.localPosition = originalPos + Random.insideUnitSphere * shakeAmount;
            yield return null;
        }

        transform.localPosition = originalPos;
    }
}