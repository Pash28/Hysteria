using UnityEngine;

public class SettingsMenuSlide : MonoBehaviour
{
    public RectTransform panel;      
    public float slideSpeed = 800f;  
    public float hiddenY = -500f;    
    public float shownY = 0f;        

    void Start()
    {
        
        panel.anchoredPosition = new Vector2(panel.anchoredPosition.x, hiddenY);
    }

    
    public void ShowMenu()
    {
        StopAllCoroutines();
        StartCoroutine(SlideCoroutine(shownY));
    }

    public void HideMenu()
    {
        StopAllCoroutines();
        StartCoroutine(SlideCoroutine(hiddenY));
    }

    private System.Collections.IEnumerator SlideCoroutine(float targetY)
    {
        while (Mathf.Abs(panel.anchoredPosition.y - targetY) > 0.1f)
        {
            float newY = Mathf.MoveTowards(panel.anchoredPosition.y, targetY, slideSpeed * Time.deltaTime);
            panel.anchoredPosition = new Vector2(panel.anchoredPosition.x, newY);
            yield return null;
        }
        panel.anchoredPosition = new Vector2(panel.anchoredPosition.x, targetY);
    }
}
