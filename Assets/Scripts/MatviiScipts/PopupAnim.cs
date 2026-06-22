using UnityEngine;
using System.Collections;

public class PopupCanvasAnimated : MonoBehaviour
{
    public float showDuration = 0.1f;
    public float hideDuration = 0.1f;
    public float startYOffset = -150f;

    private RectTransform rect;
    private CanvasGroup canvasGroup;
    private Vector2 shownPos;
    private Coroutine anim;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();

        shownPos = rect.anchoredPosition;

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        rect.anchoredPosition = shownPos + Vector2.up * startYOffset;

        gameObject.SetActive(true);
    }

    public void Open()
    {
        Debug.Log("Popup OPEN");

        if (anim != null) StopCoroutine(anim);

        gameObject.SetActive(true);
        anim = StartCoroutine(Animate(true));
    }

    public void Close()
    {
        Debug.Log("Popup CLOSE");

        if (anim != null) StopCoroutine(anim);
        anim = StartCoroutine(Animate(false));
    }

    IEnumerator Animate(bool show)
    {
        float time = 0f;

        if (show)
        {
            canvasGroup.blocksRaycasts = true;
        }
        else
        {
            canvasGroup.interactable = false;
        }

        Vector2 fromPos = show
            ? shownPos + Vector2.up * startYOffset
            : shownPos;

        Vector2 toPos = show
            ? shownPos
            : shownPos + Vector2.up * startYOffset;

        float fromAlpha = show ? 0f : 1f;
        float toAlpha = show ? 1f : 0f;

        float duration = show ? showDuration : hideDuration;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            rect.anchoredPosition = Vector2.Lerp(fromPos, toPos, t);
            canvasGroup.alpha = Mathf.Lerp(fromAlpha, toAlpha, t);

            yield return null;
        }

        rect.anchoredPosition = toPos;
        canvasGroup.alpha = toAlpha;

        if (show)
        {
            canvasGroup.interactable = true;
        }
        else
        {
            canvasGroup.blocksRaycasts = false;
            gameObject.SetActive(false);
        }
    }
}
