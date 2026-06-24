using UnityEngine;

namespace Seokmin
{
    public abstract class ItemData : ScriptableObject, IUsableItem
    {
        [Header("아이템 정보")]
        public string itemName;
        [TextArea] public string description;
        public Sprite itemIcon;

        [Header("필드에 떨어질 프리팹")]
        public GameObject fieldItemPrefab;

        public string ItemName => itemName;
        public string Description => description;

        public abstract void Use(GameObject user, GameObject item);
    }
}