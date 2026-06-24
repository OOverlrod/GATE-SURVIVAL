using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Seokmin
{
    public class QuestManager : MonoBehaviour
    {
        public static QuestManager Instance { get; private set; }

        [Header("현재 퀘스트")]
        [SerializeField] private QuestData activeQuest;

        [Header("플레이어 데이터")]
        [SerializeField] private PlayerData playerData;

        [Header("게이트 폭주 이벤트 - 씬에 배치된 게이트 타워들")]
        [SerializeField] private EnemySpawnTowerHealth[] targetGateTowers;

        public QuestData ActiveQuest => activeQuest;
        public static event Action<Transform> OnQuestTargetChanged;

        private bool gateActivationStarted = false;
        private List<GameObject> gateTowerObjects = new List<GameObject>();

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            if (activeQuest != null)
            {
                activeQuest.OnQuestUpdated += UpdateNavigationTarget;
                activeQuest.OnQuestUpdated += CheckGateTowerStage;
                activeQuest.InitQuest(this);
            }
        }

        private void Start()
        {
            InitializeAndHideGateTowers();
        }

        private void OnEnable()
        {
            EnemySpawnTowerHealth.OnTowerDestroyed += HandleTowerDestroyed;
            EnemySpawnTowerHealth.OnGateTowerDestroyed += HandleGateTowerDestroyed;
            EnemyHealth.OnEnemyKilled += HandleEnemyKilled;
            EnemySpawnTower.OnPatrolEnemyKilled += HandlePatrolEnemyKilled;
            NPCSpawnManager.OnNPCTowerDeployed += HandleNPCTowerDeployed;
        }

        private void OnDisable()
        {
            EnemySpawnTowerHealth.OnTowerDestroyed -= HandleTowerDestroyed;
            EnemySpawnTowerHealth.OnGateTowerDestroyed -= HandleGateTowerDestroyed;
            EnemyHealth.OnEnemyKilled -= HandleEnemyKilled;
            EnemySpawnTower.OnPatrolEnemyKilled -= HandlePatrolEnemyKilled;
            NPCSpawnManager.OnNPCTowerDeployed -= HandleNPCTowerDeployed;
        }

        private void InitializeAndHideGateTowers()
        {
            if (targetGateTowers == null) return;

            foreach (var gate in targetGateTowers)
            {
                if (gate != null)
                {
                    if (!gateTowerObjects.Contains(gate.gameObject))
                    {
                        gateTowerObjects.Add(gate.gameObject);
                    }

                    gate.gameObject.SetActive(false);
                }
            }
        }

        private void UpdateNavigationTarget()
        {
            if (activeQuest == null || activeQuest.CurrentStage == null) return;

            QuestStageData currentStage = activeQuest.CurrentStage;

            if (currentStage.type == QuestType.DestroyTower)
            {
                EnemySpawnTowerHealth targetTower = EnemySpawnTowerHealth.AllTowers.Find(t => t.towerIndex == currentStage.targetTowerIndex);

                if (targetTower != null)
                {
                    //Debug.Log($"[내비게이션] 현재 목표 타워 위치: {targetTower.name} ({targetTower.transform.position})");

                    OnQuestTargetChanged?.Invoke(targetTower.transform);
                }
            }
            else
            {
                OnQuestTargetChanged?.Invoke(null);
            }
        }

        private void CheckGateTowerStage()
        {
            if (activeQuest == null || activeQuest.CurrentStage == null) return;

            QuestStageData currentStage = activeQuest.CurrentStage;

            if (currentStage.type != QuestType.DestroyGateTowers)
            {
                gateActivationStarted = false; // 다른 단계로 가면 리셋 (재사용 대비)
                return;
            }

            if (gateActivationStarted) return;
            gateActivationStarted = true;

            StartCoroutine(ActivateGateTowersAfterDelay(currentStage));
        }

        private IEnumerator ActivateGateTowersAfterDelay(QuestStageData stage)
        {
            Debug.Log($"[게이트 퀘스트] {stage.gateActivationDelay}초 후 게이트 타워 활성화 예정");
            yield return new WaitForSeconds(stage.gateActivationDelay);

            foreach (var gateObj in gateTowerObjects)
            {
                if (gateObj != null)
                {
                    // 1. 오브젝트 활성화
                    gateObj.SetActive(true);

                    // 2. [추가] EnemySpawnTower를 가져와 스폰 로직을 강제로 시작시킵니다.
                    EnemySpawnTower spawnTower = gateObj.GetComponent<EnemySpawnTower>();
                    if (spawnTower != null)
                    {
                        spawnTower.ForceStartSpawning();
                    }

                    // 3. 기존 무적 버프 및 체력 활성화 처리
                    EnemySpawnTowerHealth gateHealth = gateObj.GetComponent<EnemySpawnTowerHealth>();
                    if (gateHealth != null)
                    {
                        gateHealth.ActivateWithInvincibility(stage.gateInvincibleDuration);
                    }
                }
            }
        }

        public bool IsTargetGateTower(EnemySpawnTowerHealth tower)
        {
            if (targetGateTowers == null) return false;

            foreach (var gate in targetGateTowers)
            {
                if (gate == tower) return true;
            }
            return false;
        }

        private void HandleGateTowerDestroyed(int towerIndex)
        {
            if (activeQuest != null)
            {
                activeQuest.CheckProgress(QuestType.DestroyGateTowers);
            }
        }

        private void HandleTowerDestroyed(Transform towerTransform)
        {
            if (activeQuest != null)
            {
                activeQuest.CheckProgress(QuestType.DestroyTower);
            }
        }

        private void HandleEnemyKilled(int rewardGold)
        {
            if (activeQuest != null)
            {
                activeQuest.CheckProgress(QuestType.KillEnemies);
            }
            if (playerData != null)
            {
                playerData.AddGold(rewardGold);
            }
        }

        private void HandlePatrolEnemyKilled(int towerIndex)
        {
            if (activeQuest == null || activeQuest.CurrentStage == null) return;

            QuestStageData currentStage = activeQuest.CurrentStage;

            if (currentStage.type != QuestType.KillPatrolEnemies) return;
            if (currentStage.targetTowerIndex != towerIndex) return;

            activeQuest.CheckProgress(QuestType.KillPatrolEnemies);
        }

        private void HandleNPCTowerDeployed(int deployedCount)
        {
            if (activeQuest != null)
            {
                activeQuest.CheckProgress(QuestType.DeployNPCTower);
            }
        }
    }
}