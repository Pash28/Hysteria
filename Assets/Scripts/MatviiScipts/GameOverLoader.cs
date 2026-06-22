using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameOverLoader : MonoBehaviour
{
    public string gameOverSceneName = "GameOver";

    private AsyncOperation asyncLoad;

    void Start()
    {
        StartCoroutine(PreloadScene());
    }

    IEnumerator PreloadScene()
    {
        asyncLoad = SceneManager.LoadSceneAsync(gameOverSceneName);
        asyncLoad.allowSceneActivation = false;

        while (asyncLoad.progress < 0.9f)
        {
            yield return null;
        }

        Debug.Log("GameOver scene preloaded");
    }

    public void LoadGameOver()
    {
        if (asyncLoad != null)
        {
            asyncLoad.allowSceneActivation = true;
        }
        else
        {
            SceneManager.LoadScene(gameOverSceneName);
        }
    }
}