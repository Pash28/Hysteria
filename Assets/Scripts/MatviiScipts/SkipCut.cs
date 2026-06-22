using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SkipCut : MonoBehaviour
{
    public GameObject loadingPanel;
    public CanvasGroup canvasGroup;
    public string sceneName = "NextScene";

    private bool isLoading = false;

    void Start()
    {
        loadingPanel.SetActive(false);
        canvasGroup.alpha = 0f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) && !isLoading)
        {
            StartCoroutine(LoadScene());
        }
    }

    IEnumerator LoadScene()
    {
        isLoading = true;

        loadingPanel.SetActive(true);

        
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = t;
            yield return null;
        }

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        while (!operation.isDone)
        {
            yield return null;
        }
    }
}