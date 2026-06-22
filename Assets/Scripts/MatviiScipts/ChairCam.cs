using UnityEngine;

public class ChairCameraFnafSimple : MonoBehaviour
{
    public float speed = 1.5f;
    public float maxAngle = 60f;

    private float yaw;
    private float lastMouseX;
    private bool dragging;

    void OnEnable()
    {
        yaw = transform.localEulerAngles.y;
        if (yaw > 180) yaw -= 360;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            dragging = true;
            lastMouseX = Input.mousePosition.x;
        }

        if (Input.GetMouseButtonUp(0))
        {
            dragging = false;
        }

        if (!dragging) return;

        float deltaX = Input.mousePosition.x - lastMouseX;
        lastMouseX = Input.mousePosition.x;

        yaw += deltaX * speed * 100f * Time.deltaTime;
        yaw = Mathf.Clamp(yaw, -maxAngle, maxAngle);

        transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
    }
}

