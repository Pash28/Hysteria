using UnityEngine;

public class UIButtonSound : MonoBehaviour
{
    public AudioSource clickSource;

   public void PlayClick()
{
    clickSource.PlayOneShot(clickSource.clip);
}

}
