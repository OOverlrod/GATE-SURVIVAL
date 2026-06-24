using UnityEngine;

namespace Seokmin
{
    public abstract class CharacterData : ScriptableObject
    {
        [Header("캐릭터 정보")]
        public string characterName;

        [Header("기본 능력치")]
        public int maxHealth = 100;
        public int attack = 10;

        [Header("현재 능력치")]
        public int currentMaxHealth;
        public int currentAttack;

        public virtual void Init()
        {
            currentMaxHealth = maxHealth;
            currentAttack = attack;
        }
    }
}