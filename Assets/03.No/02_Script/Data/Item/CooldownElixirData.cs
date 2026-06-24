using UnityEngine;

namespace Seokmin
{
    [CreateAssetMenu(fileName = "CooldownElixirData", menuName = "ScriptableObjects/Item/CooldownElixir", order = 3)]
    public class CooldownElixirData : ItemData
    {
        [Header("플레이어 SO 연결")]
        public PlayerData playerData;

        [Header("쿨타임 감소량")]
        public float cooldownReductionAmount = 0.05f;

        public override void Use(GameObject user, GameObject item)
        {
            if (playerData != null)
            {
                playerData.currentCooldownReduction += cooldownReductionAmount;
                playerData.currentCooldownReduction = Mathf.Min(0.5f, playerData.currentCooldownReduction);

                Debug.Log($"[아이템 사용] {ItemName} 사용 / 쿨타임 감소 : {playerData.currentCooldownReduction}");
            }
        }
    }
}