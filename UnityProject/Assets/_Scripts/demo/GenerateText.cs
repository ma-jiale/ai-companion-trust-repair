using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GenerateText : MonoBehaviour
{
    [Header("UI组件")]
    public Text dialogueText; // 对话框文本组件
    public Text speakerNameText; // 说话人名字组件
    public GameObject dialogueBox; // 对话框背景
    
    [Header("打字机效果设置")]
    public float typeSpeed = 0.05f; // 文字显示速度
    public AudioClip typingSound; // 打字音效（可选）
    
    [Header("角色名字设置")]
    public string playerName = "我"; // 玩家名字
    public string characterName = "顾昭野"; // 角色名字
    
    private AudioSource audioSource;
    private string currentText = "";
    private bool isTyping = false;
    private bool textComplete = false;
    
    // 对话结构体，包含说话人和对话内容
    [System.Serializable]
    public struct DialogueLine
    {
        public string speaker; // 说话人
        public string text; // 对话内容
        
        public DialogueLine(string speaker, string text)
        {
            this.speaker = speaker;
            this.text = text;
        }
    }
    
    // 测试对话内容
    private DialogueLine[] dialogues = {
        new DialogueLine("我", "阿野…这道题你会吗？（你指着历史书上的一段复杂关系）"),
        new DialogueLine("顾昭野", "嗯，明治维新前后的社会矛盾，关键在于武士阶层的没落和新经济政策的冲击…（他流畅地分析起来，逻辑清晰）"),
        new DialogueLine("我", "…嗯…对…"),
        new DialogueLine("顾昭野", "喂，你有在听吗？脸怎么这么红？")
    };
    private int currentDialogueIndex = 0;

    void Start()
    {
        // 获取音频组件
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
            
        // 初始化对话框
        if (dialogueBox != null)
            dialogueBox.SetActive(false);
            
        // 开始第一段对话
        ShowNextDialogue();
    }

    void Update()
    {
        // 检测鼠标点击
        if (Input.GetMouseButtonDown(0))
        {
            HandleClick();
        }
    }
    
    void HandleClick()
    {
        if (isTyping)
        {
            // 如果正在打字，加速完成显示
            StopAllCoroutines();
            dialogueText.text = currentText;
            isTyping = false;
            textComplete = true;
        }
        else if (textComplete)
        {
            // 如果文字已完成，显示下一段对话
            ShowNextDialogue();
        }
    }
    
    void ShowNextDialogue()
    {
        if (currentDialogueIndex < dialogues.Length)
        {
            DialogueLine currentDialogue = dialogues[currentDialogueIndex];
            currentText = currentDialogue.text;
            
            // 设置说话人名字
            if (speakerNameText != null)
            {
                speakerNameText.text = currentDialogue.speaker;
            }
            
            currentDialogueIndex++;
            
            // 显示对话框
            if (dialogueBox != null)
                dialogueBox.SetActive(true);
                
            // 开始打字机效果
            StartCoroutine(TypeText());
        }
        else
        {
            // 所有对话结束，隐藏对话框
            if (dialogueBox != null)
                dialogueBox.SetActive(false);
                
            Debug.Log("所有对话已结束");
        }
    }
    
    IEnumerator TypeText()
    {
        isTyping = true;
        textComplete = false;
        dialogueText.text = "";
        
        for (int i = 0; i < currentText.Length; i++)
        {
            dialogueText.text += currentText[i];
            
            // 播放打字音效
            if (typingSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(typingSound);
            }
            
            yield return new WaitForSeconds(typeSpeed);
        }
        
        isTyping = false;
        textComplete = true;
    }
    
    // 添加新对话的方法
    public void AddDialogue(string speaker, string text)
    {
        // 可以用于动态添加对话
        System.Array.Resize(ref dialogues, dialogues.Length + 1);
        dialogues[dialogues.Length - 1] = new DialogueLine(speaker, text);
    }
}
