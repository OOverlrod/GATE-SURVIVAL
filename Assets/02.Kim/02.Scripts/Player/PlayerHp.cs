using Seokmin;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHp : MonoBehaviour, IDamageable
{
    [Header("참조")]
    [SerializeField] public PlayerData playerData;

    [Header("UI")]
    [SerializeField] private Slider hpUI;

    [SerializeField] private int maxHealth;
    [SerializeField] private int currentHp;

    public bool IsDead => currentHp <= 0;
    public bool IsFullHealth => currentHp >= maxHealth;

    private void Awake()
    {
        maxHealth = playerData.currentMaxHealth;
        currentHp = maxHealth;

        InitHpUI();
        UpdateHpUI();
    }

    private void Update()
    {
        CheckMaxHealthChanged();
    }

    private void CheckMaxHealthChanged()
    {
        if (playerData == null) return;

        if (maxHealth == playerData.currentMaxHealth) return;

        int difference = playerData.currentMaxHealth - maxHealth;

        maxHealth = playerData.currentMaxHealth;

        currentHp = Mathf.Clamp(currentHp, 0, maxHealth);

        UpdateHpUI();

        //Debug.Log($"최대 체력 변경 감지 / 최대 체력 : {maxHealth}, 현재 HP : {currentHp}");
    }

    public void TakeDamage(int damage)
    {
        if (IsDead) return;

        currentHp -= damage;
        currentHp = Mathf.Clamp(currentHp, 0, maxHealth);

        UpdateHpUI();

        //Debug.Log($"플레이어 Hp : {currentHp}");
    }

    public void Heal(int amount)
    {
        if (IsDead) return;

        currentHp += amount;
        currentHp = Mathf.Clamp(currentHp, 0, maxHealth);

        UpdateHpUI();

        //Debug.Log($"플레이어 Hp : {currentHp}");
    }

    public void Revive()
    {
        maxHealth = playerData.currentMaxHealth;
        currentHp = maxHealth;

        UpdateHpUI();

        //Debug.Log("플레이어 부활");
    }
    private void InitHpUI()
    {
        if (hpUI == null) return;

        hpUI.minValue = 0;
        hpUI.maxValue = maxHealth;
        hpUI.value = currentHp;
    }

    private void UpdateHpUI()
    {
        if (hpUI == null) return;

        hpUI.maxValue = maxHealth;
        hpUI.value = currentHp;
    }

    //테스트용 컨텍스트 메뉴
    [ContextMenu("Damage 30")]
    private void TestDamage()
    {
        TakeDamage(30);
    }

    [ContextMenu("Kill Player")]
    private void TestKill()
    {
        TakeDamage(9999);
    }
}