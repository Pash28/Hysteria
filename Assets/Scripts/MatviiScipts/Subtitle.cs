using System;
using TMPro;
using UnityEngine;
using System.Collections;

public class SubtitlesController : MonoBehaviour
{
    [Serializable]
    public class Subtitle
    {
        [TextArea(2, 4)]
        public string text;

        public float delay;     
        public float duration;  
    }

    public TextMeshProUGUI subtitleText;
    public Subtitle[] subtitles;

    void Start()
    {
        subtitleText.text = " ";
        subtitleText.enabled = true;
        subtitleText.ForceMeshUpdate();
        subtitleText.enabled = false;

        StartCoroutine(PlaySubtitles());
    }

    IEnumerator PlaySubtitles()
    {
        subtitleText.enabled = false;

        foreach (Subtitle s in subtitles)
        {
            yield return new WaitForSeconds(s.delay);

            subtitleText.text = s.text;
            subtitleText.enabled = true;

            yield return new WaitForSeconds(s.duration);

            subtitleText.enabled = false;
        }
    }
}
