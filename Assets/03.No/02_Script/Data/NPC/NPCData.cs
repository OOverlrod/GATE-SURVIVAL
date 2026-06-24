using UnityEngine;

namespace Seokmin
{
    [CreateAssetMenu(fileName = "New NPC Data", menuName = "ScriptableObjects/NPCData")]
    public class NPCData : CharacterData
    {
        [Header("고용 가격")]
        public int hireGold;

        [Header("공격 사거리")]
        public float attackRange = 7f;

        [Header("업그레이드 설정")]
        public int upgradeGold = 50;
        public int upgradeHealthBonus = 100;
        public int upgradeAttackBonus = 5;
        public float upgradeRangeBonus = 2f;
        public int maxUpgradeLevel = 3;

        [Header("현재 공격 사거리")]
        public float currentAttackRange;

        [Header("현재 업그레이드 레벨")]
        public int upgradeLevel = 0;

        public override void Init()
        {
            base.Init();
            currentAttackRange = attackRange;
            upgradeLevel = 0;
        }

        public bool CanUpgrade() => upgradeLevel < maxUpgradeLevel;

        public void Upgrade()
        {
            if (!CanUpgrade()) return;
            upgradeLevel++;
            currentMaxHealth += upgradeHealthBonus;
            currentAttack += upgradeAttackBonus;
            currentAttackRange += upgradeRangeBonus;
        }
    }
}