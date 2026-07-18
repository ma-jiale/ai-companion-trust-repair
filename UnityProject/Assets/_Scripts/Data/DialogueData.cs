using UnityEngine;

[System.Serializable]
public class DialogueLine
{
    [Header("角色信息")]
    public string characterName;        // 角色名字
    public Sprite characterSprite;      // 角色立绘
    
    [Header("对话内容")]
    [TextArea(3, 6)]
    public string dialogueText;         // 对话文本
    
    [Header("音频")]
    public AudioClip voiceClip;         // 语音文件（可选）
}

[CreateAssetMenu(fileName = "New Dialogue", menuName = "Visual Novel/Dialogue Data")]
public class DialogueData : ScriptableObject
{
    [Header("场景信息")]
    public string sceneName;            // 场景名称
    public int actNumber;               // 第几幕
    public Sprite backgroundSprite;     // 背景图片
    public AudioClip backgroundMusic;   // 背景音乐
    
    [Header("对话内容")]
    public DialogueLine[] dialogueLines; // 这个场景的所有对话
}
