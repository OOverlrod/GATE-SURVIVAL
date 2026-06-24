using UnityEngine;

namespace Seokmin
{
    [CreateAssetMenu(fileName = "SingleMagicData", menuName = "ScriptableObjects/MagicData/Single", order = 1)]
    public class SingleMagicData : MagicData
    {
        public override MagicType MagicType => MagicType.Single;
    }
}