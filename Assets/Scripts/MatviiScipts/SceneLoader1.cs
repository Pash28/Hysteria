using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    public GameObject fadePanel;
    public Animator fadeAnimator;
    public float fadeTime = 0.5f;

    public void OnStartButton(int sceneIndex)
    {
        fadePanel.SetActive(true);          // включаем панель
        StartCoroutine(LoadScene(sceneIndex));
    }

    IEnumerator LoadScene(int sceneIndex)
    {
        fadeAnimator.Play("FadeIn");        // проигрываем фейд
        yield return new WaitForSeconds(fadeTime);

        SceneManager.LoadScene(sceneIndex); // грузим сцену
    }
}
