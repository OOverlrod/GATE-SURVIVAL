using Seokmin;
using TMPro;
using UnityEngine;

public class PlayerStatusUI : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private PlayerData playerData;

    [Header("Text 참조")]
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private TMP_Text currentAttackText;
    [SerializeField] private TMP_Text currentCooldownText;

    private int lastGold;
    private int lastAttack;
    private float lastCooldown;

    private void Start()
    {
        RefreshUI(true);
    }

    private void Update()
    {
        RefreshUI(false);
    }

    private void RefreshUI(bool force)
    {
        if (playerData == null) return;

        if (force || lastGold != playerData.Gold)
        {
            lastGold = playerData.Gold;

            if (goldText != null)
                goldText.text = $"{lastGold}";
        }

        if (force || lastAttack != playerData.currentAttack)
        {
            lastAttack = playerData.currentAttack;

            if (currentAttackText != null)
                currentAttackText.text = $"{lastAttack}";
        }

        if (force || !Mathf.Approximately(lastCooldown, playerData.currentCooldownReduction))
        {
            lastCooldown = playerData.currentCooldownReduction;

            if (currentCooldownText != null)
                currentCooldownText.text = $"{lastCooldown * 100f:0}";
        }
    }
}