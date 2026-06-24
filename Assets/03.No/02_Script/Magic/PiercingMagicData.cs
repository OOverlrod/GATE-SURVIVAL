using UnityEngine;

namespace Seokmin
{
    [CreateAssetMenu(fileName = "PiercingMagicData", menuName = "ScriptableObjects/MagicData/Piercing", order = 2)]
    public class PiercingMagicData : MagicData
    {
        public override MagicType MagicType => MagicType.Piercing;

    }
}