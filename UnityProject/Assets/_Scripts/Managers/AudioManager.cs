using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    
    [Header("Audio Sources")]
    public AudioSource bgmSource;        // 背景音乐播放器
    public AudioSource sfxSource;        // 音效播放器
    
    [Header("Audio Settings")]
    [Range(0f, 1f)]
    public float bgmVolume = 0.7f;       // 背景音乐音量
    [Range(0f, 1f)]
    public float sfxVolume = 1f;         // 音效音量
    
    public float fadeSpeed = 1f;         // 淡入淡出速度
    
    private AudioClip currentBGM;
    private Coroutine fadeCoroutine;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            // 初始化音频设置
            if (bgmSource != null)
            {
                bgmSource.loop = true;
                bgmSource.volume = bgmVolume;
            }
            
            if (sfxSource != null)
            {
                sfxSource.volume = sfxVolume;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    // 播放背景音乐
    public void PlayBGM(AudioClip bgmClip)
    {
        if (bgmClip == null || bgmSource == null) return;
        
        // 如果正在播放相同的音乐，则不需要切换
        if (currentBGM == bgmClip && bgmSource.isPlaying) return;
        
        currentBGM = bgmClip;
        
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }
        
        fadeCoroutine = StartCoroutine(FadeToBGM(bgmClip));
    }
    
    // 淡入淡出切换背景音乐
    System.Collections.IEnumerator FadeToBGM(AudioClip newBGM)
    {
        // 如果当前有音乐在播放，先淡出
        if (bgmSource.isPlaying)
        {
            float startVolume = bgmSource.volume;
            while (bgmSource.volume > 0)
            {
                bgmSource.volume -= startVolume * fadeSpeed * Time.deltaTime;
                yield return null;
            }
            bgmSource.Stop();
        }
        
        // 切换音乐并淡入
        bgmSource.clip = newBGM;
        bgmSource.Play();
        
        while (bgmSource.volume < bgmVolume)
        {
            bgmSource.volume += bgmVolume * fadeSpeed * Time.deltaTime;
            yield return null;
        }
        
        bgmSource.volume = bgmVolume;
    }
    
    // 停止背景音乐
    public void StopBGM()
    {
        if (bgmSource != null && bgmSource.isPlaying)
        {
            if (fadeCoroutine != null)
            {
                StopCoroutine(fadeCoroutine);
            }
            fadeCoroutine = StartCoroutine(FadeOutBGM());
        }
    }
    
    System.Collections.IEnumerator FadeOutBGM()
    {
        float startVolume = bgmSource.volume;
        while (bgmSource.volume > 0)
        {
            bgmSource.volume -= startVolume * fadeSpeed * Time.deltaTime;
            yield return null;
        }
        
        bgmSource.Stop();
        bgmSource.volume = bgmVolume;
        currentBGM = null;
    }
    
    // 播放音效
    public void PlaySFX(AudioClip sfxClip)
    {
        if (sfxClip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(sfxClip);
        }
    }
    
    // 设置音量
    public void SetBGMVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        if (bgmSource != null)
        {
            bgmSource.volume = bgmVolume;
        }
    }
    
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
        }
    }
}
