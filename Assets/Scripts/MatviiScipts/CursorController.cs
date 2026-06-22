using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public static CursorManager Instance;

    void Awake()
    {
        // Singleton (чтобы можно было вызывать из любого места)
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    // 🔓 Включить курсор (для UI)
    public void EnableCursor()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    // 🔒 Выключить курсор (для игры)
    public void DisableCursor()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // 🔁 Переключатель (если нужно)
    public void ToggleCursor()
    {
        if (Cursor.visible)
            DisableCursor();
        else
            EnableCursor();
    }
}