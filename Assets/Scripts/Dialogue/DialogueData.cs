using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Dialogue", menuName = "Dialogue/New Dialogue")]
public class DialogueData : ScriptableObject
{
    public string characterName;
    public string npcname;
    public Color npcColor = Color.white;
    public Color playerColor = Color.cyan;
    public Sprite npcSprite;
    public Sprite dSprite;

    public List<DialogueNode> nodes;
}