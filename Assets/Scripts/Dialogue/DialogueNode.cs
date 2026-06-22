using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DialogueNode
{
    public string npcText;

    public AudioClip voice;
    public float voiceDuration = 2f;

    public List<DialogueChoice> choices;
}