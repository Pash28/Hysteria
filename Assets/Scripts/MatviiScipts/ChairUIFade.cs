using UnityEngine;
using System.Collections;

public class ChairUI : MonoBehaviour
{
    [Header("button settings")]
    public RectTransform[] buttons;
    public float[] delays; 

    public float slideDistance = 200f;
    public float duration = 0.3f;

    CanvasGroup[] groups;
    Vector2[] shownPos;

    void Awake()
    {
        int n = buttons.Length;
        groups = new CanvasGroup[n];
        shownPos = new Vector2[n];

        for (int i = 0; i < n; i++)
        {
            var btn = buttons[i];
            shownPos[i] = btn.anchoredPosition;

            if (!btn.TryGetComponent(out CanvasGroup cg))
                cg = btn.gameObject.AddComponent<CanvasGroup>();
            groups[i] = cg;

            btn.anchoredPosition += Vector2.down * slideDistance;
            cg.alpha = 0f;
            cg.interactable = false;
            cg.blocksRaycasts = false;
        }
    }

    public void Show()
    {
        for (int i = 0; i < buttons.Length; i++)
            StartCoroutine(SlideButton(i, true));
    }

    public void Hide()
    {
        for (int i = 0; i < buttons.Length; i++)
            StartCoroutine(SlideButton(i, false));
    }

    IEnumerator SlideButton(int i, bool show)
    {
        if (show && delays.Length > i)
            yield return new WaitForSeconds(delays[i]);

        RectTransform btn = buttons[i];
        CanvasGroup cg = groups[i];

        Vector2 start = btn.anchoredPosition;
        Vector2 end = show ? shownPos[i] : shownPos[i] + Vector2.down * slideDistance;

        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;
            btn.anchoredPosition = Vector2.Lerp(start, end, t);
            cg.alpha = show ? Mathf.Lerp(0,1,t) : Mathf.Lerp(1,0,t);
            yield return null;
        }

        btn.anchoredPosition = end;
        cg.alpha = show ? 1 : 0;
        cg.interactable = show;
        cg.blocksRaycasts = show;
    }
}
