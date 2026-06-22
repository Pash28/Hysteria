using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class AutoSceneTimer : MonoBehaviour
{
    [Header("Timer")]
    public float delayBeforeFade = 66f;

    [Header("Fade")]
    public GameObject fadePanel;
    public Animator fadeAnimator;
    public float fadeTime = 1f;

    [Header("Scene")]
    public int sceneIndex;

    void Start()
    {
        fadePanel.SetActive(false);              
        StartCoroutine(TimerAndLoad());
    }

    IEnumerator TimerAndLoad()
    {
        float timer = delayBeforeFade;

        while (timer > 0f)
        {
            timer -= Time.deltaTime;
            yield return null;                  
        }

        fadePanel.SetActive(true);
        fadeAnimator.Play("FadeIn");            
        yield return new WaitForSeconds(fadeTime);

        SceneManager.LoadScene(sceneIndex);     
    }
}
