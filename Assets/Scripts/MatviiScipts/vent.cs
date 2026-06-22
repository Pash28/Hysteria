using UnityEngine;

public class FanRotate : MonoBehaviour
{
    public float speed = 1500f;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
            audioSource.Play();
    }

    void Update()
    {
        transform.Rotate(Vector3.right * speed * Time.deltaTime, Space.Self);
    }
}
