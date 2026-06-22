using UnityEngine;

public class CameraSwitcherSavePosition : MonoBehaviour
{
    [Header("Cameras")]
    public Camera playerCamera;   // основная камера, та что в игроке
    public Camera chairCamera;    // фиксированная камера (стул)

    [Header("Optional")]
    public MonoBehaviour playerCameraController; // ссылка на скрипт управления камерой (если есть)

    private bool isUsingChair = false;

    // Сохраняем состояние камеры игрока
    private Vector3 savedPosition;
    private Quaternion savedRotation;
    private Transform savedParent;
    private bool savedControllerEnabled;

    void Start()
    {
        if (playerCamera == null)
        {
            Debug.LogError("CameraSwitcherSavePosition: playerCamera не назначена.");
            enabled = false;
            return;
        }

        if (chairCamera == null)
        {
            Debug.LogError("CameraSwitcherSavePosition: chairCamera не назначена.");
            enabled = false;
            return;
        }

        // По умолчанию - игроковая камера активна
        playerCamera.enabled = true;
        chairCamera.enabled = false;

        if (playerCameraController != null)
            playerCameraController.enabled = true;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!isUsingChair)
                SwitchToChair();
            else
                SwitchBackToPlayer();
        }
    }

    private void SwitchToChair()
    {
        // Сохраняем текущее состояние игроковой камеры (мировая позиция/вращение и parent)
        savedPosition = playerCamera.transform.position;
        savedRotation = playerCamera.transform.rotation;
        savedParent = playerCamera.transform.parent;
        savedControllerEnabled = playerCameraController != null ? playerCameraController.enabled : false;

        // Отключаем контроллер (чтобы он не двигал камеру пока активна камера стула)
        if (playerCameraController != null)
            playerCameraController.enabled = false;

        // Отключаем игроковую камеру и включаем камеру стула
        playerCamera.enabled = false;
        chairCamera.enabled = true;

        isUsingChair = true;
    }

    private void SwitchBackToPlayer()
    {
        // Отключаем камеру стула
        chairCamera.enabled = false;

        // Восстанавливаем parent/позицию/вращение игроковой камеры
        playerCamera.transform.SetParent(savedParent, worldPositionStays: true); // сохраняем мировую позицию при установке родителя
        playerCamera.transform.position = savedPosition;
        playerCamera.transform.rotation = savedRotation;

        // Включаем игроковую камеру
        playerCamera.enabled = true;

        // Включаем контроллер (после восстановления трансформа)
        if (playerCameraController != null)
            playerCameraController.enabled = savedControllerEnabled;

        isUsingChair = false;
    }
}
