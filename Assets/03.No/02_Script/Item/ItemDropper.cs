using System.Collections.Generic;
using UnityEngine;

namespace Seokmin
{
    public class ItemDropper : MonoBehaviour
    {
        [Header("아이템 드랍 테이블")]
        [SerializeField] private List<ItemData> dropItemPool;

        [Header("드랍 확률")]
        [Range(0f, 100f)]
        [SerializeField] private float dropChance = 10f;

        public void DropItem()
        {
            if (dropItemPool == null || dropItemPool.Count == 0) return;

            float randomDice = Random.Range(0f, 100f);

            if (randomDice <= dropChance)
            {
                int randomIndex = Random.Range(0, dropItemPool.Count);

                ItemData selectedItem = dropItemPool[randomIndex];

                if (selectedItem != null && selectedItem.fieldItemPrefab != null)
                {
                    Vector3 spawnPos = transform.position + Vector3.up * 0.2f;

                    GameObject dropObj = Instantiate(selectedItem.fieldItemPrefab, spawnPos, Quaternion.identity);

                    //Debug.Log($"[아이템 드랍] {selectedItem.itemName} 이(가) 드랍 되었습니다.");
                }
            }
        }
    }

}
