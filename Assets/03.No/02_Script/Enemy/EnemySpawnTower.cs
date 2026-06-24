using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Seokmin
{
    public class EnemySpawnTower : MonoBehaviour
    {
        [Header("적 SO 및 프리팹 설정")]
        [SerializeField] private EnemyData patrolEnemy;
        [SerializeField] private EnemyData rushEnemy;
        [SerializeField] private GameObject patrolEnemyPrefab;
        [SerializeField] private GameObject rushEnemyPrefab;

        [Header("스폰 포인트 설정")]
        [SerializeField] private Transform spawnPoint;

        [Header("정찰병 수 설정")]
        [SerializeField] private int patrolEnemyCount = 3;

        [Header("스폰 주기 설정")]
        [Tooltip("스폰 주기")]
        [SerializeField] private float spawnInterval = 10f;
        [Tooltip("1마리당 딜레이")]
        [SerializeField] private float spawnDelayPerUnit = 1.5f;

        [Header("웨이브 물량 설정")]
        [Tooltip("초기 마리수")]
        [SerializeField] private int baseSpawnCount = 1;
        [Tooltip("최대 마리수")]
        [SerializeField] private int maxSpawnCount = 4;
        [Tooltip("몇 웨이브마다 +1마리")]
        [SerializeField] private int waveStepInterval = 3;

        [Header("해당 웨이브 마다 증가")]
        [SerializeField] private int statIncreaseInterval = 5;
        [Tooltip("체력 증가량")]
        [SerializeField] private int healthIncreaseAmount = 10;
        [Tooltip("공격력 증가량")]
        [SerializeField] private int attackIncreaseAmount = 5;

        private int currentWaveLevel = 1;
        private EnemyData rushEnemyInstance;

        private List<GameObject> activePatrolEnemies = new List<GameObject>();
        public bool IsAllPatrolEnemiesDead => activePatrolEnemies.Count == 0;

        public static event Action<int> OnAllPatrolEnemiesCleared;
        public static event Action<int> OnPatrolEnemyKilled;
        private bool patrolClearedFired = false;
        private EnemySpawnTowerHealth towerHealth;

        private bool hasStarted = false;

        private void Awake()
        {
            towerHealth = GetComponent<EnemySpawnTowerHealth>();
        }

        private void OnEnable()
        {
            EnemyHealth.OnEnemyKilled += HandleEnemyKilled;

            if (!hasStarted)
            {
                if (QuestManager.Instance != null && towerHealth != null)
                {
                    if (QuestManager.Instance.IsTargetGateTower(towerHealth))
                    {
                        Debug.Log($"[{gameObject.name}] 퀘스트 타워로 확인되어 자동 스폰을 대기합니다.");
                        return;
                    }
                }

                hasStarted = true;
                InitializeAndStartSpawning();
            }
        }

        private void OnDisable()
        {
            EnemyHealth.OnEnemyKilled -= HandleEnemyKilled;
        }

        private void InitializeAndStartSpawning()
        {
            if (rushEnemy != null)
            {
                rushEnemyInstance = Instantiate(rushEnemy);
                rushEnemyInstance.Init();
            }

            SpawnPatrolEnemy();
            StartCoroutine(SpawnRushEnemy());
        }

        private void HandleEnemyKilled(int rewardGold)
        {
            int beforeCount = activePatrolEnemies.Count;

            activePatrolEnemies.RemoveAll(enemy =>
            {
                if (enemy == null) return true;

                EnemyHealth health = enemy.GetComponent<EnemyHealth>();
                return health != null && health.IsDead;
            });

            int killedCount = beforeCount - activePatrolEnemies.Count;

            if (killedCount > 0 && towerHealth != null)
            {
                for (int i = 0; i < killedCount; i++)
                {
                    OnPatrolEnemyKilled?.Invoke(towerHealth.towerIndex);
                }
            }

            if (!patrolClearedFired && activePatrolEnemies.Count == 0 && towerHealth != null)
            {
                patrolClearedFired = true;
                OnAllPatrolEnemiesCleared?.Invoke(towerHealth.towerIndex);
            }
        }

        private void SpawnPatrolEnemy()
        {
            if (patrolEnemy == null || patrolEnemyPrefab == null) return;

            patrolEnemy.Init();

            for (int i = 0; i < patrolEnemyCount; i++)
            {
                GameObject patrolObj = Instantiate(
                    patrolEnemyPrefab, spawnPoint.position, Quaternion.identity);
                patrolObj.name = $"Enemy_Patrol_{i}";

                activePatrolEnemies.Add(patrolObj);

                EnemyTargetScanner scanner = patrolObj.GetComponent<EnemyTargetScanner>();
                if (scanner != null)
                    scanner.SetupSpawnCenter(transform.position);

                if (towerHealth != null)
                {
                    EnemyHealth health = patrolObj.GetComponent<EnemyHealth>();
                    if (health != null)
                        health.SetupPatrolQuestGate(towerHealth.towerIndex);
                }
            }
        }

        private IEnumerator SpawnRushEnemy()
        {
            if (rushEnemyInstance == null || rushEnemyPrefab == null) yield break;

            while (true)
            {
                yield return new WaitForSeconds(spawnInterval);

                int spawnAmount = CalculateSpawnAmount();

                if (currentWaveLevel > 1 && (currentWaveLevel - 1) % statIncreaseInterval == 0)
                    ApplyStatIncrease();

                Debug.Log($"[{gameObject.name} / 웨이브 {currentWaveLevel}] " +
                          $"{spawnAmount}마리 | HP: {rushEnemyInstance.currentMaxHealth} " +
                          $"| 공격력: {rushEnemyInstance.currentAttack}");

                for (int i = 0; i < spawnAmount; i++)
                {
                    SpawnOneRushEnemy(i);
                    yield return new WaitForSeconds(spawnDelayPerUnit);
                }

                currentWaveLevel++;
            }
        }

        private void SpawnOneRushEnemy(int indexInWave)
        {
            if (spawnPoint == null) return;

            Vector3 randomOffset = new Vector3(UnityEngine.Random.Range(-1.5f, 1.5f), 0f, UnityEngine.Random.Range(-1.5f, 1.5f));
            Vector3 rawPos = spawnPoint.position + randomOffset;

            Vector3 spawnPos = NavMesh.SamplePosition(rawPos, out NavMeshHit hit, 2f, NavMesh.AllAreas)
                ? hit.position
                : spawnPoint.position;

            GameObject rushObj = Instantiate(
        rushEnemyPrefab, spawnPos, Quaternion.identity);

            rushObj.name = $"Enemy_Rush_W{currentWaveLevel}_{indexInWave + 1}";

            EnemyFSMController fsm = rushObj.GetComponent<EnemyFSMController>();
            if (fsm != null)
                fsm.enemyData = rushEnemyInstance;

            EnemyHealth health = rushObj.GetComponent<EnemyHealth>();
            if (health != null)
                health.InitHealth();

            EnemyTargetScanner scanner = rushObj.GetComponent<EnemyTargetScanner>();
            if (scanner != null)
                scanner.SetupSpawnCenter(transform.position);
        }

        private int CalculateSpawnAmount()
        {
            int amount = baseSpawnCount + ((currentWaveLevel - 1) / waveStepInterval);
            return Mathf.Min(amount, maxSpawnCount);
        }

        private void ApplyStatIncrease()
        {
            rushEnemyInstance.currentMaxHealth += healthIncreaseAmount;
            rushEnemyInstance.currentAttack += attackIncreaseAmount;
        }

        public void ForceStartSpawning()
        {
            StopAllCoroutines();

            hasStarted = true;

            if (towerHealth == null)
            {
                towerHealth = GetComponent<EnemySpawnTowerHealth>();
            }

            if (rushEnemy != null && rushEnemyInstance == null)
            {
                rushEnemyInstance = Instantiate(rushEnemy);
                rushEnemyInstance.Init();
            }

            activePatrolEnemies.Clear();
            patrolClearedFired = false;

            SpawnPatrolEnemy();
            StartCoroutine(SpawnRushEnemy());

            Debug.Log($"[{gameObject.name}] 외부 강제 호출로 스폰 로직이 완벽하게 가동되었습니다!");
        }
    }
}