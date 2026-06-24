using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MagicCooldownUI : MonoBehaviour
{
    [SerializeField] private Image cooldownImage;
    [SerializeField] private TMP_Text cooldownText;

    public void SetCooldown(float currentTime, float maxTime)
    {
        if (cooldownImage == null)
        {
            return;
        }

        if (maxTime <= 0f)
        {
            cooldownImage.fillAmount = 0f;

            if (cooldownText != null)
            {
                cooldownText.text = "";
            }

            return;
        }

        cooldownImage.fillAmount = currentTime / maxTime;

        if (cooldownText != null)
        {
            if (currentTime > 0f)
            {
                cooldownText.text = Mathf.CeilToInt(currentTime).ToString();
            }
            else
            {
                cooldownText.text = "";
            }
        }
    }

    public void ResetCooldown()
    {
        if (cooldownImage == null)
        {
            return;
        }

        cooldownImage.fillAmount = 0f;

        if (cooldownText != null)
        {
            cooldownText.text = "";
        }
    }
}