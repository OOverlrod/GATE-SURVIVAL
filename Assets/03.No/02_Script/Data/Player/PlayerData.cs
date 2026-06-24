using System;
using UnityEngine;

namespace Seokmin
{
    [CreateAssetMenu(fileName = "PlayerData", menuName = "ScriptableObjects/Character/Player", order = 1)]
    public class PlayerData : CharacterData
    {
        [Header("쿨타임 감소")]
        public float cooldownReduction = 0f;

        [Header("현재 쿨타임 감소")]
        public float currentCooldownReduction;

        [Header("보유 골드")]
        [SerializeField] private int gold = 0;

        public int Gold => gold;
        public event Action<int> OnGoldChanged;

        private void OnEnable()
        {
            Init();
        }

        public override void Init()
        {
            base.Init();

            currentCooldownReduction = cooldownReduction;
            gold = 0;
            OnGoldChanged?.Invoke(gold);
        }

        public void AddGold(int amount)
        {
            if (amount <= 0) return;

            gold += amount;
            Debug.Log($"[골드 획득] +{amount}Gold / 보유 골드 : {gold}Gold");

            OnGoldChanged?.Invoke(gold);
        }

        public bool ConsumeGold(int amount)
        {
            if (amount <= 0) return false;

            if (gold >= amount)
            {
                gold -= amount;
                Debug.Log($"[골드 소비] -{amount}Gold / 보유 골드 : {gold}Gold");

                OnGoldChanged?.Invoke(gold);
                return true;
            }

            Debug.Log($"[골드 부족] 필요 : {amount}Gold / 보유 골드 : {gold}Gold");
            return false;
        }
    }
}