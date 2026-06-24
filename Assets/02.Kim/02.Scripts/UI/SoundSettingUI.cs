using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SoundSettingUI : MonoBehaviour
{
    [Header("슬라이더 참조")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Text 참조")]
    [SerializeField] private TMP_Text masterText;
    [SerializeField] private TMP_Text bgmText;
    [SerializeField] private TMP_Text sfxText;

    private void Start()
    {

        masterSlider.onValueChanged.AddListener(SetMaster);
        bgmSlider.onValueChanged.AddListener(SetBGM);
        sfxSlider.onValueChanged.AddListener(SetSFX);

        UpdateTexts();
    }
    private void UpdateTexts()
    {
        masterText.text = Mathf.RoundToInt(masterSlider.value * 10).ToString();
        bgmText.text = Mathf.RoundToInt(bgmSlider.value * 10).ToString();
        sfxText.text = Mathf.RoundToInt(sfxSlider.value * 10).ToString();
    }
    private void SetMaster(float value)
    {
        masterText.text = Mathf.RoundToInt(value * 10).ToString();
    }

    private void SetBGM(float value)
    {
        bgmText.text = Mathf.RoundToInt(value * 10).ToString();
    }

    private void SetSFX(float value)
    {
        sfxText.text = Mathf.RoundToInt(value * 10).ToString();
    }
}