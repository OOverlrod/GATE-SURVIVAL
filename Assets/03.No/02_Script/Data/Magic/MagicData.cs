using UnityEngine;

namespace Seokmin
{
    public abstract class MagicData : ScriptableObject
    {
        [Header("마법 정보")]
        public string magicName;
        public abstract MagicType MagicType { get; }
        [TextArea] public string description;
        public Sprite magicIcon;

        [Header("능력치 설정")]
        public float damage = 15f;
        public float speed = 8f;
        public float cooldown = 1.0f;

        [Header("해금 여부")]
        public bool isUnlocked = false;

        [Header("투사체 발사 후 자동으로 파괴될 시간")]
        public float lifeTime = 5.0f;

        [Header("투사체 프리팹")]
        public GameObject projectilePrefab;
    }
}