using UnityEngine;

public class HorizontalCameraSwing : MonoBehaviour
{
    [Header("Swing Settings")]
    public float swingAngle = 15f; 
    public float swingSpeed = 1f; 
    public bool randomStartOffset = true; 

    private float timeOffset;

    void Start()
    {
        timeOffset = randomStartOffset ? Random.Range(0f, 100f) : 0f;
    }

    void Update()
    {
        
        float yRotation = Mathf.Sin((Time.time + timeOffset) * swingSpeed) * swingAngle;

        
        Vector3 euler = transform.localEulerAngles;
        euler.y = yRotation;
        transform.localEulerAngles = euler;
    }
}
