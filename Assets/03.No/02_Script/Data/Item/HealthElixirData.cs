using UnityEngine;

namespace Seokmin
{
    [CreateAssetMenu(fileName = "HealthElixirData", menuName = "ScriptableObjects/Item/HealthElixir", order = 1)]
    public class HealthElixirData : ItemData
    {
        [Header("플레이어 SO 연결")]
        public PlayerData playerdata;

        [Header("체력 증가량")]
        public int healthIncreaseAmount = 10;

        public override void Use(GameObject user, GameObject item)
        {
            if (playerdata != null)
            {
                playerdata.currentMaxHealth += healthIncreaseAmount;

                Debug.Log($"[아이템 사용] {itemName} 사용 / 최대 체력 증가 : {playerdata.currentMaxHealth}");
            }
        }
    }

}