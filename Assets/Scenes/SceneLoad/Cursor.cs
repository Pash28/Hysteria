using UnityEngine;
using UnityEngine.SceneManagement;

public class CursorByScene : MonoBehaviour
{
    public string[] cursorScenes; 

    void Awake()
    {
        if (FindObjectsOfType<CursorByScene>().Length > 1)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        UpdateCursor();
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateCursor();
    }

    void UpdateCursor()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        bool enableCursor = false;

        foreach (string scene in cursorScenes)
        {
            if (scene == currentScene)
            {
                enableCursor = true;
                break;
            }
        }

        if (enableCursor)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
}