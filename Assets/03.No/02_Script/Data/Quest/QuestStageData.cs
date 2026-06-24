using UnityEngine;

namespace Seokmin
{
    public enum QuestType
    {
        KillEnemies,
        KillPatrolEnemies,
        DestroyTower,
        DeployNPCTower,
        DestroyGateTowers
    }

    [CreateAssetMenu(fileName = "NewQuestStage", menuName = "ScriptableObjects/QuestStageData")]
    public class QuestStageData : ScriptableObject
    {
        [Header("퀘스트 정보")]
        [TextArea]
        public string stageDescription;
        public QuestType type;

        [Header("퀘스트 목표 수치")]
        public int targetCount = 1;
        private int currentCount = 0;

        [Header("타워 퀘스트 용 (파괴/정찰병 공용)")]
        public int targetTowerIndex = 0;

        [Header("게이트 폭주 이벤트 설정")]
        [Tooltip("활성화 전 대기 시간(초)")]
        public float gateActivationDelay = 10f;

        [Tooltip("활성화 후 무적 시간(초)")]
        public float gateInvincibleDuration = 10f;

        public int CurrentCount => currentCount;
        public bool IsStageCompleted { get; private set; }

        public void InitStage()
        {
            currentCount = 0;
            IsStageCompleted = false;
        }

        public bool StageProgress()
        {
            if (IsStageCompleted) return true;

            currentCount++;
            
            if (currentCount >= targetCount)
            {
                IsStageCompleted = true;
            }

            return IsStageCompleted;
        }
    }
}
