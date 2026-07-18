using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject dialoguePanel;     // 对话框面板
    public Text characterNameText;       // 角色名字显示
    public Text dialogueText;           // 对话内容显示
    public Image characterImage;        // 角色立绘
    public Image backgroundImage;       // 添加背景图片组件
    
    [Header("Settings")]
    public float textSpeed = 0.05f;     // 打字速度
    
    private DialogueData currentDialogue;
    private int currentLineIndex = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;
    
    void Update()
    {
        // 检测点击继续对话
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            if (isTyping)
            {
                // 如果正在打字，立即显示完整文本
                CompleteText();
            }
            else if (dialoguePanel.activeInHierarchy)
            {
                // 否则进入下一行对话
                NextLine();
            }
        }
    }
    
    public void StartDialogue(DialogueData dialogue)
    {
        currentDialogue = dialogue;
        currentLineIndex = 0;
        
        // 设置背景图片
        SetBackground(dialogue.backgroundSprite);
        
        dialoguePanel.SetActive(true);
        ShowCurrentLine();
    }
    
    void SetBackground(Sprite backgroundSprite)
    {
        if (backgroundImage != null && backgroundSprite != null)
        {
            backgroundImage.sprite = backgroundSprite;
            Debug.Log($"背景切换为: {backgroundSprite.name}");
        }
        else if (backgroundSprite == null)
        {
            Debug.Log("当前场景没有设置背景图片");
        }
    }
    
    public void NextLine()
    {
        currentLineIndex++;
        
        if (currentLineIndex < currentDialogue.dialogueLines.Length)
        {
            ShowCurrentLine();
        }
        else
        {
            EndDialogue();
        }
    }
    
    void ShowCurrentLine()
    {
        DialogueLine line = currentDialogue.dialogueLines[currentLineIndex];
        
        // 设置角色名字
        characterNameText.text = line.characterName;
        
        // 设置角色立绘
        if (line.characterSprite != null)
        {
            characterImage.sprite = line.characterSprite;
            characterImage.gameObject.SetActive(true);
        }
        else
        {
            characterImage.gameObject.SetActive(false);
        }
        
        // 开始打字效果
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        typingCoroutine = StartCoroutine(TypeText(line.dialogueText));
    }
    
    IEnumerator TypeText(string text)
    {
        isTyping = true;
        dialogueText.text = "";
        
        foreach (char c in text)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
        
        isTyping = false;
    }
    
    void CompleteText()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        
        // 立即显示完整文本
        DialogueLine line = currentDialogue.dialogueLines[currentLineIndex];
        dialogueText.text = line.dialogueText;
        isTyping = false;
    }
    
    void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        
        // 通知GameManager对话结束
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnDialogueFinished();
        }
    }
}
