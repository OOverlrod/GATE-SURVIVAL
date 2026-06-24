using System;
using System.Collections;
using UnityEngine;

namespace Seokmin
{
    public class EnemyHealth : MonoBehaviour, IDamageable
    {
        public static event Action<int> OnEnemyKilled;

        [Header("현재 체력")]
        [SerializeField]
        private int currentHealth;

        [Header("보상 골드")]
        [SerializeField] private int rewardGold = 10;

        [Header("플레이어 공격 판정 범위")]
        [SerializeField] private float playerDetectionRadius = 1.5f;

        [Header("정찰병 퀘스트 게이트 (정찰병에게만 적용, 스폰 시 주입)")]
        private bool isPatrolEnemy = false;
        private int patrolTowerIndex = -1;

        private bool isDead = false;
        private bool isKilledByPlayer = false;
        private bool isInitialized = false;

        private EnemyFSMController fsmController;
        private CapsuleCollider myCollider;
        private ItemDropper itemDropper;

        private Coroutine stopCoroutine;

        public bool IsDead => isDead;

        private void Awake()
        {
            fsmController = GetComponent<EnemyFSMController>();
            myCollider = GetComponent<CapsuleCollider>();
            itemDropper = GetComponent<ItemDropper>();
        }

        private void Start()
        {
            if (!isInitialized)
            {
                InitHealth();
            }
        }

        public void InitHealth()
        {
            if (isInitialized) return;

            if (fsmController != null && fsmController.enemyData != null)
            {
                currentHealth = fsmController.enemyData.currentMaxHealth;
            }

            isInitialized = true;
        }
        public void SetupPatrolQuestGate(int towerIndex)
        {
            isPatrolEnemy = true;
            patrolTowerIndex = towerIndex;
        }

        private bool IsBlockedByQuestGate()
        {
            if (!isPatrolEnemy) return false;

            if (QuestManager.Instance == null || QuestManager.Instance.ActiveQuest == null)
                return false;

            var currentStage = QuestManager.Instance.ActiveQuest.CurrentStage;

            if (currentStage == null || currentStage.type != QuestType.KillPatrolEnemies)
            {
                Debug.Log($"[정찰병 무적] {gameObject.name}: 현재 퀘스트 단계가 KillPatrolEnemies가 아닙니다.");
                return true;
            }

            if (currentStage.targetTowerIndex != patrolTowerIndex)
            {
                Debug.Log($"[정찰병 무적] {gameObject.name}: 현재 퀘스트 목표 타워가 아닙니다. (목표: {currentStage.targetTowerIndex}, 소속: {patrolTowerIndex})");
                return true;
            }

            return false;
        }

        public void TakeDamage(int damage)
        {
            if (isDead) return;
            if (IsBlockedByQuestGate()) return;

            isKilledByPlayer = CheckIfHitByPlayer();
            currentHealth -= damage;
            //Debug.Log($"[적 피격] {gameObject.name} 남은 체력: {currentHealth}");

            if (currentHealth <= 0)
            {
                Die();
            }
            else
            {
                fsmController?.TriggerHit();

                if (stopCoroutine != null) StopCoroutine(stopCoroutine);
                stopCoroutine = StartCoroutine(StopForSeconds(1.0f));
            }
        }

        private IEnumerator StopForSeconds(float duration)
        {
            var agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
            if (agent != null)
            {
                fsmController.isStunned = true;
                agent.isStopped = true;
                agent.velocity = Vector3.zero;
            }

            yield return new WaitForSeconds(duration);

            if (agent != null && !isDead)
            {
                agent.isStopped = false;
                fsmController.isStunned = false;
            }
        }

        private bool CheckIfHitByPlayer()
        {
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, playerDetectionRadius);
            foreach (var col in hitColliders)
            {
                if (col.CompareTag("Player") || col.CompareTag("Bullet"))
                    return true;
            }
            return false;
        }

        private void Die()
        {
            if (stopCoroutine != null)
            {
                StopCoroutine(stopCoroutine);
                stopCoroutine = null;
            }

            SoundManager.Instance.PlaySFX("EnemyDie", transform.position);
            isDead = true;
            fsmController?.ChangeState(EnemyState.Die);
            itemDropper?.DropItem();
            if (isKilledByPlayer) OnEnemyKilled?.Invoke(rewardGold);
            Destroy(gameObject, 2.0f);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, playerDetectionRadius);
        }
    }
}