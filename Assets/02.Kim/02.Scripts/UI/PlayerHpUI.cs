using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHpUI : MonoBehaviour
{
    [SerializeField] private Image hpImage;
    [SerializeField] private TMP_Text hpText;

    public void SetHp(float currentHp, float maxHp)
    {
        if (maxHp <= 0f) return;

        float hpRatio = currentHp / maxHp;

        if (hpImage != null)
        {
            hpImage.fillAmount = hpRatio;
        }

        if (hpText != null)
        {
            hpText.text = $"{Mathf.CeilToInt(currentHp)} / {Mathf.CeilToInt(maxHp)}";
        }
    }
}
