using System.Collections.Generic;
using UnityEngine;

public class GlitchSwitcher : MonoBehaviour
{
    [Header("NPCs")]
    public List<GameObject> npcList = new List<GameObject>();

    [Header("Settings")]
    public float switchInterval = 10f; // каждые 10 секунд
    public int blinkTimes = 5;          // сколько раз моргнуть
    public float blinkDuration = 0.1f;  // время одного моргания

    private int currentIndex = 0;
    private float timer = 0f;
    private bool isBlinking = false;

    void Start()
    {
        if (npcList == null || npcList.Count == 0)
        {
            Debug.LogError("NPCSwitcherSimple: npcList пуст!");
            enabled = false;
            return;
        }

        // Выключаем всех NPC
        for (int i = 0; i < npcList.Count; i++)
            npcList[i].SetActive(false);

        // Включаем первого
        npcList[0].SetActive(true);
    }

    void Update()
    {
        if (isBlinking) return;

        timer += Time.deltaTime;
        if (timer >= switchInterval)
        {
            timer = 0f;
            StartCoroutine(BlinkAndSwitch());
        }
    }

    System.Collections.IEnumerator BlinkAndSwitch()
    {
        isBlinking = true;
        GameObject currentNPC = npcList[currentIndex];

        // Мигание (глитч эффект)
        for (int i = 0; i < blinkTimes; i++)
        {
            if (currentNPC != null)
                currentNPC.SetActive(!currentNPC.activeSelf);
            yield return new WaitForSeconds(blinkDuration);
        }

        // Выключаем текущего
        if (currentNPC != null)
            currentNPC.SetActive(false);

        // Следующий NPC
        currentIndex = (currentIndex + 1) % npcList.Count;
        GameObject nextNPC = npcList[currentIndex];
        if (nextNPC != null)
            nextNPC.SetActive(true);

        isBlinking = false;
    }
}
