using UnityEngine;

namespace Seokmin
{
    [CreateAssetMenu(fileName = "AttackElixirData", menuName = "ScriptableObjects/Item/AttackElixir", order = 2)]
    public class AttackElixirData : ItemData
    {
        [Header("플레이어 SO 연결")]
        public PlayerData playerData;

        [Header("공격력 증가량")]
        public int attackIncreaseAmount = 2;

        public override void Use(GameObject user, GameObject item)
        {
            if (playerData != null)
            {
                playerData.currentAttack += attackIncreaseAmount;

                Debug.Log($"[아이템 사용] {itemName} 사용 / 공격력 증가 : {playerData.currentAttack}");
            }
        }
    }
}