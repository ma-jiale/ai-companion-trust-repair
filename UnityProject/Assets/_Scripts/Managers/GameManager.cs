using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    [Header("Game Progress")]
    public int currentAct = 1;      // 当前幕数 (1-3)
    public int currentScene = 0;    // 当前场景索引
    
    [Header("Managers")]
    public DialogueManager dialogueManager;
    public AudioManager audioManager;   // 添加音频管理器引用
    
    [Header("Story Data")]
    public DialogueData[] act1Scenes;
    public DialogueData[] act2Scenes;
    public DialogueData[] act3Scenes;
    public DialogueData[] act4Scenes;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        StartGame();
    }
    
    public void StartGame()
    {
        currentAct = 1;
        currentScene = 0;
        LoadCurrentScene();
    }
    
    public void NextScene()
    {
        currentScene++;
        
        // 检查当前幕是否结束
        if (IsCurrentActFinished())
        {
            if (currentAct < 4)
            {
                // 进入下一幕
                currentAct++;
                currentScene = 0;
                Debug.Log($"进入第{currentAct}幕");
                LoadCurrentScene();
            }
            else
            {
                // 游戏结束
                EndGame();
            }
        }
        else
        {
            // 继续当前幕的下一个场景
            LoadCurrentScene();
        }
    }
    
    void LoadCurrentScene()
    {
        DialogueData sceneData = GetCurrentSceneData();
        if (sceneData != null)
        {
            Debug.Log($"加载场景: 第{currentAct}幕 场景{currentScene + 1} - {sceneData.sceneName}");
            
            // 处理背景音乐
            if (audioManager != null)
            {
                if (sceneData.backgroundMusic != null)
                {
                    // 有新的背景音乐，播放它
                    audioManager.PlayBGM(sceneData.backgroundMusic);
                }
                else
                {
                    // 没有背景音乐，停止当前播放的音乐
                    audioManager.StopBGM();
                    Debug.Log("当前场景没有背景音乐，停止播放");
                }
            }
            
            dialogueManager.StartDialogue(sceneData);
        }
        else
        {
            Debug.LogWarning($"找不到场景数据: 第{currentAct}幕 场景{currentScene}");
        }
    }
    
    DialogueData GetCurrentSceneData()
    {
        DialogueData[] currentActScenes = GetCurrentActScenes();
        
        if (currentActScenes != null && currentScene < currentActScenes.Length)
        {
            return currentActScenes[currentScene];
        }
        
        return null;
    }
    
    DialogueData[] GetCurrentActScenes()
    {
        switch (currentAct)
        {
            case 1: return act1Scenes;
            case 2: return act2Scenes;
            case 3: return act3Scenes;
            case 4: return act4Scenes;
            default: return null;
        }
    }
    
    bool IsCurrentActFinished()
    {
        DialogueData[] currentActScenes = GetCurrentActScenes();
        return currentActScenes == null || currentScene >= currentActScenes.Length;
    }
    
    void EndGame()
    {
        Debug.Log("游戏结束！感谢游玩！");
        // 停止背景音乐
        if (audioManager != null)
        {
            audioManager.StopBGM();
        }
        // 可以在这里添加结束画面逻辑
        Application.Quit(); // 如果想直接退出游戏
    }
    
    // 供外部调用的方法
    public void OnDialogueFinished()
    {
        // 当一段对话结束时，自动进入下一个场景
        NextScene();
    }
    
    // 调试信息
    public void GetCurrentStatus()
    {
        Debug.Log($"当前状态: 第{currentAct}幕, 场景{currentScene}");
        DialogueData[] scenes = GetCurrentActScenes();
        if (scenes != null)
        {
            Debug.Log($"当前幕总场景数: {scenes.Length}");
        }
    }
    
    // 调试用 - 可以在Inspector中手动跳转
    [ContextMenu("Next Scene")]
    public void DebugNextScene()
    {
        NextScene();
    }
    
    [ContextMenu("Restart Game")]
    public void DebugRestartGame()
    {
        StartGame();
    }
    
    [ContextMenu("Show Current Status")]
    public void DebugShowStatus()
    {
        GetCurrentStatus();
    }
}
