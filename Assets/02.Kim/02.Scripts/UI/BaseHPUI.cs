using Seokmin;
using UnityEngine;
using UnityEngine.UI;

public class BaseHealthUI : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private BaseHealth baseHealth;
    [SerializeField] private Slider hpSlider;

    private void Start()
    {
        if (baseHealth == null)
        {
            Debug.LogError("BaseHealth가 연결되지 않았습니다.");
            return;
        }

        if (hpSlider == null)
        {
            Debug.LogError("Slider가 연결되지 않았습니다.");
            return;
        }

        hpSlider.maxValue = baseHealth.MaxHealth;
        hpSlider.value = baseHealth.CurrentHealth;
    }

    private void Update()
    {
        hpSlider.maxValue = baseHealth.MaxHealth;
        hpSlider.value = baseHealth.CurrentHealth;

        //Debug.Log($"Base HP : {baseHealth.CurrentHealth}/{baseHealth.MaxHealth}");
    }
}