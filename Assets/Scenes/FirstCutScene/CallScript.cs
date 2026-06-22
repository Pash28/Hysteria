using UnityEngine;
using System.Collections;

public class PhoneCallController : MonoBehaviour
{
    public AudioSource audioSource;

    public AudioClip ringClip;
    public AudioClip pickupClip;
    public AudioClip voiceClip;
    public AudioClip hangupClip;

    public float delayBeforeRing = 2f;
    public float ringDuration = 4f;

    void Start()
    {
        StartCoroutine(CallRoutine());
    }

    IEnumerator CallRoutine()
    {
        
        yield return new WaitForSeconds(delayBeforeRing);

        
        audioSource.clip = ringClip;
        audioSource.loop = true;
        audioSource.Play();

        yield return new WaitForSeconds(ringDuration);

        audioSource.Stop();
        audioSource.loop = false;

       
        audioSource.clip = pickupClip;
        audioSource.Play();
        yield return new WaitForSeconds(pickupClip.length);

       
        audioSource.clip = voiceClip;
        audioSource.Play();
        yield return new WaitForSeconds(voiceClip.length);

        
        audioSource.clip = hangupClip;
        audioSource.Play();
    }
}
