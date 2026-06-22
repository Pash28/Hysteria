using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class KeyboardMenu : MonoBehaviour
{
    public List<Button> buttons;
    private int currentIndex = 0;

    void Start()
    {
        UpdateSelection();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            currentIndex--;
            if (currentIndex < 0)
                currentIndex = buttons.Count - 1;

            UpdateSelection();
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            currentIndex++;
            if (currentIndex >= buttons.Count)
                currentIndex = 0;

            UpdateSelection();
        }

        if (Input.GetKeyDown(KeyCode.Return))
        {
            buttons[currentIndex].onClick.Invoke();
        }
    }

    void UpdateSelection()
    {
        for (int i = 0; i < buttons.Count; i++)
        {
            ColorBlock colors = buttons[i].colors;

            if (i == currentIndex)
            {
                colors.normalColor = Color.grey; 
            }
            else
            {
                colors.normalColor = Color.white;
            }

            buttons[i].colors = colors;
        }
    }
}