using UnityEngine;

namespace Seokmin
{
    [CreateAssetMenu(fileName = "PointMagicData", menuName = "ScriptableObjects/MagicData/Point", order = 3)]
    public class PointMagicData : MagicData
    {
        public override MagicType MagicType => MagicType.Point;

        [Header("지점 범위 설정")]
        public float explosionRadius = 2.5f;
    }
}