using UnityEngine;

namespace Seokmin
{
    public class FieldItem : MonoBehaviour, IUsableItem
    {
        [Header("아이템 데이터")]
        [SerializeField] private ItemData itemData;

        public string ItemName => itemData != null ? itemData.ItemName : string.Empty;
        public string Description => itemData != null ? itemData.Description : string.Empty;

        public void SetItem(ItemData data)
        {
            itemData = data;
        }

        public ItemData ItemData => itemData;

        public void Use(GameObject user, GameObject item)
        {
            if (itemData != null)
            {
                itemData.Use(user, gameObject);
                SoundManager.Instance.PlaySFX("ItemGet", transform.position);
                Destroy(gameObject);
            }
        }
    }
}