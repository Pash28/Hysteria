using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CutSceneend : MonoBehaviour
{
    [SerializeField]
    Image screenoff;


    public void ScreenOffStart()
    {
        StartCoroutine(ScreenOff(0f));
    }
    public IEnumerator ScreenOff(float timer)
    {
        while (timer > 0)
        {
            timer -= Time.deltaTime;

            yield return null;
        }


        while (screenoff.color.a >= 0)
        {
           
            float letterimgAlpha = screenoff.GetComponent<Image>().color.a;
           
            letterimgAlpha += Time.deltaTime;
         
         screenoff.color =
                new Color(screenoff.color.r,
                screenoff.color.g, screenoff.color.b, letterimgAlpha);
           
            yield return null;
        }



    }
}
