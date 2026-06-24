using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Seokmin
{
    [CreateAssetMenu(fileName = "NewQuest", menuName = "ScriptableObjects/QuestData")]
    public class QuestData : ScriptableObject
    {
        [Header("메인 퀘스트 시나리오")]
        [SerializeField] private List<QuestStageData> questStages = new List<QuestStageData>();

        [Header("다음 단계로 넘어가는 딜레이")]
        [SerializeField] private float nextStageDelay = 1f;

        private int currentStageIndex = 0;
        public bool IsCompleted { get; private set; }

        public event Action OnQuestUpdated;
        public event Action OnQuestCompleted;

        private MonoBehaviour coroutineRunner;

        public QuestStageData CurrentStage
        {
            get
            {
                if (currentStageIndex >= 0 && currentStageIndex < questStages.Count)
                {
                    return questStages[currentStageIndex];
                }

                return null;
            }
        }

        public void InitQuest(MonoBehaviour runner)
        {
            coroutineRunner = runner;
            currentStageIndex = 0;
            IsCompleted = false;

            foreach (var stage in questStages)
            {
                if (stage != null)
                {
                    stage.InitStage();
                }
            }

            //Debug.Log($"[퀘스트 시작] {CurrentStage.stageDescription}");
        }

        public void CheckProgress(QuestType targettype)
        {
            if (IsCompleted || CurrentStage == null) return;

            if (CurrentStage.type == targettype)
            {
                if (CurrentStage.IsStageCompleted) return;

                bool isStageCleared = CurrentStage.StageProgress();
                OnQuestUpdated?.Invoke();

                if (isStageCleared)
                {
                    if (coroutineRunner != null)
                    {
                        coroutineRunner.StartCoroutine(GoToNextStageDelayed());
                    }
                    else
                    {
                        GoToNextStage();
                    }
                }
            }
        }

        private IEnumerator GoToNextStageDelayed()
        {
            yield return new WaitForSeconds(nextStageDelay);
            GoToNextStage();
        }

        private void GoToNextStage()
        {
            currentStageIndex++;

            if (currentStageIndex >= questStages.Count)
            {
                CompleteQuest();
            }
            else
            {
                //Debug.Log($"[다음 퀘스트] {CurrentStage.stageDescription}");
                OnQuestUpdated?.Invoke();
            }
        }

        private void CompleteQuest()
        {
            IsCompleted = true;
            //Debug.Log($"[게임 오버] 모든 퀘스트를 완료하고 승리했습니다!");
            OnQuestCompleted?.Invoke();
            if (StageSceneManager.Instance != null)
            {
                StageSceneManager.Instance.LoadVictoryScene();
            }
        }
    }
}