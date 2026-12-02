using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Serializable]
    public struct SceneBGM
    {
        public string sceneName;
        public AudioClip bgmClip;
    }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Scene BGM")]
    [SerializeField] private List<SceneBGM> sceneBGMs = new List<SceneBGM>();

    [Header("Default SFX")]
    [SerializeField] public Slider volumeSlider;

    private Coroutine bgmFadeRoutine;
    private const string VolumeKey = "MasterVolume";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 1f);
        ApplyVolume(savedVolume);
    }

    private void Start()
    {
        ApplySavedVolume();
        ApplySavedBGMVolume();

        PlaySceneBGM(SceneManager.GetActiveScene().name);
    }

    private void OnEnable()
    {
        // ลงทะเบียนรับอีเวนต์เมื่อมีการโหลด Scene ใหม่เสร็จ
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        // ยกเลิกการลงทะเบียนเมื่อ Script ถูกทำลาย
        SceneManager.sceneLoaded -= OnSceneLoaded;
        UnbindSlider();
    }

    //private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    //{
    //    GameObject sliderObj = GameObject.FindWithTag("VolumeSlider");
    //    Slider foundSlider = sliderObj != null ? sliderObj.GetComponent<Slider>() : null;

    //    BindSlider(foundSlider != null ? foundSlider : volumeSlider);

    //    //ApplySavedVolume();
    //    //ApplySavedBGMVolume();

    //    //PlaySceneBGM(scene.name);
    //}
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UnbindSlider();

        GameObject sliderObj = GameObject.FindWithTag("VolumeSlider");
        Slider foundSlider = sliderObj != null ? sliderObj.GetComponent<Slider>() : null;

        if (foundSlider != null)
        {
            BindSlider(foundSlider);
        }
        else
        {
            volumeSlider = null;
        }
    }
    private void BindSlider(Slider targetSlider)
    {
        volumeSlider = targetSlider;
        if (volumeSlider == null) return;

        float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 1f);
        AudioListener.volume = savedVolume;

        volumeSlider.onValueChanged.RemoveListener(SetMasterVolume);
        volumeSlider.SetValueWithoutNotify(savedVolume);
        volumeSlider.onValueChanged.AddListener(SetMasterVolume);
    }

    private void UnbindSlider()
    {
        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveListener(SetVolume);
        }
    }

    public void SetVolume(float value)
    {
        ApplyVolume(value);
        PlayerPrefs.SetFloat(VolumeKey, value);
    }

    private void ApplyVolume(float value)
    {
        AudioListener.volume = value;
    }

    private void ApplySavedVolume()
    {
        float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        AudioListener.volume = savedVolume;

        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveAllListeners();
            volumeSlider.value = savedVolume;
            volumeSlider.onValueChanged.AddListener(SetMasterVolume);
        }
    }

    private void ApplySavedBGMVolume()
    {
        float savedVolume = PlayerPrefs.GetFloat("BGMVolume", 1f);

        if (bgmSource != null)
        {
            bgmSource.volume = savedVolume;
        }
    }

    public void PlaySceneBGM(string sceneName)
    {
        foreach (SceneBGM item in sceneBGMs)
        {
            if (item.sceneName == sceneName)
            {
                PlayBGM(item.bgmClip);
                return;
            }
        }
    }

    public void PlayBGM(AudioClip clip)
    {
        if (clip == null || bgmSource == null) return;
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;

        float keepVolume = bgmSource.volume;
        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.volume = keepVolume;
        bgmSource.Play();
    }

    // เรียกใช้เพื่อลดหรือเพิ่มความดังของ BGM (เช่น AudioManager.Instance.SetBGMVolume(0.25f);)
    public void SetBGMVolume(float targetVolume, float fadeDuration = 0.5f)
    {
        float clamped = Mathf.Clamp01(targetVolume);

        PlayerPrefs.SetFloat("BGMVolume", clamped);
        PlayerPrefs.Save();

        if (bgmSource == null) return;

        if (bgmFadeRoutine != null)
        {
            StopCoroutine(bgmFadeRoutine);
        }

        bgmFadeRoutine = StartCoroutine(
            FadeBGMVolume(clamped, fadeDuration)
        );
    }

    private IEnumerator FadeBGMVolume(float targetVolume, float fadeDuration)
    {
        if (fadeDuration <= 0f)
        {
            bgmSource.volume = targetVolume;
            bgmFadeRoutine = null;
            yield break;
        }

        float startVolume = bgmSource.volume;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            bgmSource.volume = Mathf.Lerp(startVolume, targetVolume, elapsed / fadeDuration);
            yield return null;
        }

        bgmSource.volume = targetVolume;
        bgmFadeRoutine = null;
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip);
    }

    public void SetMasterVolume(float volume)
    {
        float clampedVolume = Mathf.Clamp01(volume);

        AudioListener.volume = clampedVolume;

        PlayerPrefs.SetFloat("MasterVolume", clampedVolume);
        PlayerPrefs.Save();
    }
}