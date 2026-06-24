using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingUI : MonoBehaviour
{
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;

    [SerializeField] private TMP_Text masterText;
    [SerializeField] private TMP_Text bgmText;
    [SerializeField] private TMP_Text sfxText;

    private void Start()
    {
        masterSlider.value = SoundManager.Instance.MasterVolume;
        bgmSlider.value = SoundManager.Instance.BGMVolume;
        sfxSlider.value = SoundManager.Instance.SFXVolume;

        masterSlider.onValueChanged.AddListener((val) => {
            SoundManager.Instance.SetMasterVolume(val);
            UpdateTexts();
        });

        bgmSlider.onValueChanged.AddListener((val) => {
            SoundManager.Instance.SetBGMVolume(val);
            UpdateTexts();
        });

        sfxSlider.onValueChanged.AddListener((val) => {
            SoundManager.Instance.SetSFXVolume(val);
            UpdateTexts();
        });

        UpdateTexts();
    }

    public void UpdateTexts()
    {
        masterText.text = Mathf.RoundToInt(masterSlider.value * 10).ToString();
        bgmText.text = Mathf.RoundToInt(bgmSlider.value * 10).ToString();
        sfxText.text = Mathf.RoundToInt(sfxSlider.value * 10).ToString();
    }

    public void SetMaster(float value)
    {
        masterText.text = Mathf.RoundToInt(value * 10).ToString();
    }

    public void SetBGM(float value)
    {
        bgmText.text = Mathf.RoundToInt(value * 10).ToString();
    }

    public void SetSFX(float value)
    {
        sfxText.text = Mathf.RoundToInt(value * 10).ToString();
    }
}