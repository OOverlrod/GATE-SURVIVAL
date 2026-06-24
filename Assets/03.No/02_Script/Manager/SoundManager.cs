using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("소리 설정 프리팹")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private GameObject sfxPrefab;

    private Coroutine fadeCoroutine;

    public float MasterVolume { get; private set; } = 1.0f;
    public float BGMVolume { get; private set; } = 1.0f;
    public float SFXVolume { get; private set; } = 1.0f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        switch (scene.name)
        {
            case "Lobby":
                PlayBGM("LobbyBGM");
                break;
            case "Ready":
                PlayBGM("ReadyBGM");
                break;
            case "Main":
                PlayBGM("MainBGM");
                break;
            case "Victory":
                PlayBGM("VictoryBGM");
                break;
            case "Defeat":
                PlayBGM("DefeatBGM");
                break;
        }
    }

    public void PlaySFX(string fileName, Vector3 position)
    {
        AudioClip clip = Resources.Load<AudioClip>("Sounds/" + fileName);
        if (clip != null)
        {
            GameObject sfxObj = Instantiate(sfxPrefab, position, Quaternion.identity);
            AudioSource source = sfxObj.GetComponent<AudioSource>();

            source.volume = SFXVolume;

            AudioSource template = sfxPrefab.GetComponent<AudioSource>();
            if (template != null)
            {
                source.rolloffMode = template.rolloffMode;
                source.maxDistance = template.maxDistance;
                source.minDistance = template.minDistance;
                source.spatialBlend = 1f;
            }

            source.clip = clip;
            source.Play();

            Destroy(sfxObj, clip.length);
        }
    }

    public void PlayBGM(string fileName)
    {
        AudioClip clip = Resources.Load<AudioClip>("Sounds/" + fileName);
        if (clip != null && bgmSource.clip != clip)
        {
            if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
            fadeCoroutine = StartCoroutine(FadeAndPlayBGM(clip));
        }
    }

    private IEnumerator FadeAndPlayBGM(AudioClip newClip)
    {
        float duration = 1.0f;
        float startVolume = bgmSource.volume;

        while (bgmSource.volume > 0)
        {
            bgmSource.volume -= startVolume * Time.deltaTime / duration;
            yield return null;
        }

        bgmSource.Stop();
        bgmSource.clip = newClip;

        bgmSource.loop = true;
        bgmSource.Play();

        bgmSource.volume = 0;
        while (bgmSource.volume < startVolume)
        {
            bgmSource.volume += startVolume * Time.deltaTime / duration;
            yield return null;
        }

        bgmSource.volume = startVolume;
    }

    public void SetMasterVolume(float volume)
    {
        MasterVolume = volume;
        AudioListener.volume = MasterVolume;
    }

    public void SetBGMVolume(float volume)
    {
        BGMVolume = volume;
        bgmSource.volume = BGMVolume;
    }

    public void SetSFXVolume(float volume)
    {
        SFXVolume = volume;
    }
}