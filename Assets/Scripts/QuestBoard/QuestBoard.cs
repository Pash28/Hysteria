using UnityEngine;
using System.Collections;

public class QuestBoardController : MonoBehaviour
{
    public RectTransform board;
    public RectTransform button;

    public Vector2 boardHidden;
    public Vector2 boardShown;

    public Vector2 buttonHidden;
    public Vector2 buttonShown;

    public float speed = 5f;

    bool isOpen = false;

    public void ToggleBoard()
    {
        StopAllCoroutines();

        if (isOpen)
        {
            StartCoroutine(Move(board, boardHidden));
            StartCoroutine(Move(button, buttonHidden));
        }
        else
        {
            StartCoroutine(Move(board, boardShown));
            StartCoroutine(Move(button, buttonShown));
        }

        isOpen = !isOpen;
    }

    IEnumerator Move(RectTransform obj, Vector2 target)
    {
        while (Vector2.Distance(obj.anchoredPosition, target) > 0.1f)
        {
            obj.anchoredPosition = Vector2.Lerp(
                obj.anchoredPosition,
                target,
                Time.deltaTime * speed
            );

            yield return null;
        }

        obj.anchoredPosition = target;
    }
}