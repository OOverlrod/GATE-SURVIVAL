using UnityEngine;

namespace Seokmin
{
    public enum EnemyType
    {
        Rush,
        Patrol
    }

    [CreateAssetMenu(fileName = "EnemyData", menuName = "ScriptableObjects/Character/Enemy", order = 2)]
    public class EnemyData : CharacterData
    {
        [Header("적 타입 설정")]
        public EnemyType enemyType;

        [Header("이동 속도")]
        public float moveSpeed = 3f;

        [System.NonSerialized]
        public float currentMoveSpeed;

        public override void Init()
        {
            base.Init();

            currentMoveSpeed = moveSpeed;
        }
    }
}