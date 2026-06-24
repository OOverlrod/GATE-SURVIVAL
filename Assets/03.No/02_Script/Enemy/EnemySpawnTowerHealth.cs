using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Seokmin
{
    public class EnemySpawnTowerHealth : MonoBehaviour, IDamageable
    {
        [Header("타워 체력")]
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private int currentHealth;

        [Header("타워 인덱스 설정")]
        public int towerIndex = 0;

        private bool isDestroyed = false;
        private EnemySpawnTower spawnTower;

        private bool isGateInvincible = false;
        private Coroutine invincibleCoroutine;

        public static List<EnemySpawnTowerHealth> AllTowers = new List<EnemySpawnTowerHealth>();
        public static event Action<Transform> OnTowerDestroyed;
        public static event Action<int> OnGateTowerDestroyed;

        private void Awake()
        {
            if (!AllTowers.Contains(this))
            {
                AllTowers.Add(this);
            }

            spawnTower = GetComponent<EnemySpawnTower>();
        }

        private void Start()
        {
            currentHealth = maxHealth;
        }

        private void OnDisable()
        {
            if (invincibleCoroutine != null)
            {
                StopCoroutine(invincibleCoroutine);
                invincibleCoroutine = null;
            }
        }

        public void ActivateWithInvincibility(float invincibleDuration)
        {
            gameObject.SetActive(true);

            if (invincibleCoroutine != null)
                StopCoroutine(invincibleCoroutine);

            isGateInvincible = true;
            invincibleCoroutine = StartCoroutine(GateInvincibilityTimer(invincibleDuration));
        }

        private IEnumerator GateInvincibilityTimer(float duration)
        {
            Debug.Log($"[게이트 타워] {gameObject.name} 활성화, 무적 시작 ({duration}초)");
            yield return new WaitForSeconds(duration);
            isGateInvincible = false;
            Debug.Log($"[게이트 타워] {gameObject.name} 무적 해제, 데미지 가능");
        }

        public void TakeDamage(int damage)
        {
            if (isDestroyed) return;

            if (isGateInvincible)
            {
                Debug.Log($"[게이트 타워 무적] {gameObject.name} 아직 무적 시간입니다.");
                return;
            }

            if (spawnTower != null && !spawnTower.IsAllPatrolEnemiesDead)
            {
                Debug.Log($"[스폰 타워 무적] {gameObject.name}의 정찰병들이 아직 살아있습니다! 정찰병을 먼저 처치하세요.");
                return;
            }

            if (QuestManager.Instance != null && QuestManager.Instance.ActiveQuest != null)
            {
                var currentStage = QuestManager.Instance.ActiveQuest.CurrentStage;

                if (currentStage != null)
                {
                    if (currentStage.type == QuestType.DestroyTower)
                    {
                        if (currentStage.targetTowerIndex != this.towerIndex)
                        {
                            Debug.Log($"[스폰 타워 무적] {gameObject.name}은 현재 퀘스트 목표가 아닙니다! (현재 목표 타워 인덱스: {currentStage.targetTowerIndex})");
                            return;
                        }
                    }
                    else if (currentStage.type == QuestType.DestroyGateTowers)
                    {
                        if (!QuestManager.Instance.IsTargetGateTower(this))
                        {
                            Debug.Log($"[스폰 타워 무적] {gameObject.name}은 현재 게이트 퀘스트 목표가 아닙니다.");
                            return;
                        }
                    }
                    else
                    {
                        Debug.Log($"[스폰 타워 무적] 현재 퀘스트는 타워 파괴 단계가 아닙니다. (현재 퀘스트 타입: {currentStage.type})");
                        return;
                    }
                }
            }

            currentHealth -= damage;
            Debug.Log($"[스폰 타워] {gameObject.name}의 남은 체력 : {currentHealth}/{maxHealth}");

            if (currentHealth <= 0)
            {
                TowerDestroy();
            }
        }

        private void TowerDestroy()
        {
            isDestroyed = true;
            currentHealth = 0;
            Debug.Log($"[스폰 타워 파괴] {gameObject.name} 이(가) 무너졌습니다!");

            AllTowers.Remove(this);
            OnTowerDestroyed?.Invoke(this.transform);
            OnGateTowerDestroyed?.Invoke(this.towerIndex);
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            if (AllTowers.Contains(this))
            {
                AllTowers.Remove(this);
            }
        }
    }
}