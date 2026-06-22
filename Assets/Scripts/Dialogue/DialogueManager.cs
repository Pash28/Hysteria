using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    public GameObject dialoguePanel;

    public TMP_Text nameText;
    public TMP_Text dialogueText;
    public Image npcSprite;
    public Image dSprite;

    public Button choiceButton1;
    public Button choiceButton2;

    [Header("Voice")]
    public AudioSource voiceSource;

    private DialogueData currentDialogue;
    private int currentNode;

    [Header("CanvasToHide")]
    public GameObject[] canvasToHide;

    void Awake()
    {
        Instance = this;
    }

    public void StartDialogue(DialogueData dialogue)
    {
        foreach (GameObject canvas in canvasToHide)
        {
            if (canvas != null)
                canvas.SetActive(false);
        }

        dialoguePanel.SetActive(true);

        currentDialogue = dialogue;
        currentNode = 0;

        ShowNPCNode();
    }

    void ShowNPCNode()
    {
        DialogueNode node = currentDialogue.nodes[currentNode];

        dSprite.sprite = currentDialogue.dSprite;
        npcSprite.sprite = currentDialogue.npcSprite;
        nameText.text = currentDialogue.characterName;
        nameText.color = currentDialogue.npcColor;

        dialogueText.text = node.npcText;
        dialogueText.color = currentDialogue.npcColor;

        
        PlayVoice(node.voice, node.voiceDuration);

        SetupChoice(choiceButton1, 0);
        SetupChoice(choiceButton2, 1);
    }

    void SetupChoice(Button button, int index)
    {
        DialogueNode node = currentDialogue.nodes[currentNode];

        if (index < node.choices.Count)
        {
            button.gameObject.SetActive(true);

            button.GetComponentInChildren<TMP_Text>().text =
                node.choices[index].playerText;

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => Choose(index));
        }
        else
        {
            button.gameObject.SetActive(false);
        }
    }

    void Choose(int choiceIndex)
    {
        
        StopVoice();

        DialogueChoice choice = currentDialogue.nodes[currentNode].choices[choiceIndex];

        nameText.text = currentDialogue.characterName;
        nameText.color = currentDialogue.playerColor;

        dialogueText.text = choice.playerText;
        dialogueText.color = currentDialogue.playerColor;

        currentNode = choice.nextNode;

        Invoke(nameof(ShowNPCNode), 1.5f);
    }

    void PlayVoice(AudioClip clip, float duration)
    {
        StopVoice();

        if (clip == null)
            return;

        voiceSource.clip = clip;
        voiceSource.Play();

        CancelInvoke(nameof(StopVoice));
        Invoke(nameof(StopVoice), duration);
    }

    void StopVoice()
    {
        if (voiceSource != null && voiceSource.isPlaying)
        {
            voiceSource.Stop();
        }
    }

    public void EndDialogue()
    {
        StopVoice();

        dialoguePanel.SetActive(false);

        foreach (GameObject canvas in canvasToHide)
        {
            if (canvas != null)
                canvas.SetActive(true);
        }
    }
}
