using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player;
    public PlayerController playerController;

    public float sensitivity = 2f;
    public float maxAngle = 80f;

    [Header("Head Bob")]
    public float bobSpeed = 10f;
    public float bobAmount = 0.05f;

    private float rotationX;
    private float bobTimer;
    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }
    
    void LateUpdate()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        player.Rotate(Vector3.up * mouseX);

        rotationX += mouseY;
        rotationX = Mathf.Clamp(rotationX, -maxAngle, maxAngle);
        transform.localRotation = Quaternion.Euler(rotationX, 0, 0);

        HandleHeadBob();
    }

    

    void HandleHeadBob()
    {
        if (playerController != null && playerController.IsMoving)
        {
            bobTimer += Time.deltaTime * bobSpeed;
            float y = Mathf.Sin(bobTimer) * bobAmount;
            transform.localPosition = startPos + Vector3.up * y;
        }
        else
        {
            bobTimer = 0f;
            transform.localPosition = Vector3.Lerp(
                transform.localPosition,
                startPos,
                Time.deltaTime * 10f
            );
        }
    }
}
