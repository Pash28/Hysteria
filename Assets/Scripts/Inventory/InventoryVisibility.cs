using UnityEngine;
using UnityEngine.SceneManagement;

public class InventoryCanvasController : MonoBehaviour
{
    [Header("Canvas")]
    public GameObject inventoryCanvas;

    [Header("Scenes where inventory is hidden")]
    public string[] hideInScenes;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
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
        UpdateInventoryVisibility(scene.name);
    }

    void UpdateInventoryVisibility(string sceneName)
    {
        bool shouldHide = false;

        foreach (string s in hideInScenes)
        {
            if (sceneName == s)
            {
                shouldHide = true;
                break;
            }
        }

        if (inventoryCanvas != null)
            inventoryCanvas.SetActive(!shouldHide);
    }
}