using UnityEngine;
using System.Collections;

namespace Seokmin
{
    public class EnemyTargetScanner : MonoBehaviour
    {
        [Header("적 데이터 SO")]
        [SerializeField] private EnemyData enemyData;

        [Header("시야 및 추적 설정")]
        [Tooltip("최초로 적을 발견하는 시야 범위")]
        public float chaseRange = 4f;
        [Tooltip("추격 중일 때 확장 시야 범위")]
        public float activeTrackingRange = 8f;
        [Tooltip("스폰 타워로부터 멀어질 수 있는 최대 한계 범위")]
        public float maxChaseRange = 15f;

        [Header("놓침 방지 타이머")]
        [Tooltip("시야에서 놓친 후, 집으로 복귀하기 전까지 추격을 유지할 시간")]
        [SerializeField] private float targetLossTimeout = 1.5f;
        private float targetLossTimer = 0f;

        [Header("재추격 제한 설정")]
        [Tooltip("타겟을 한 번 놓아준 뒤, 다시 추격을 시작하기까지 걸리는 최소 대기 시간")]
        [SerializeField] private float reChaseCooldown = 2.5f;
        private float reChaseTimer = 0f;

        [Header("최적화 설정")]
        [Tooltip("스캔 연산 주기 (0.1s = 초당 10번 스캔)")]
        [SerializeField] private float scanInterval = 0.1f;

        [HideInInspector] public Transform moveTarget;
        [HideInInspector] public Vector3 spawnPoint;
        [HideInInspector] public bool isTargetTracked = false;

        private Transform baseTransform;
        private Transform targetTransform;
        private EnemyFSMController fsmController;
        private Collider[] hitColliders = new Collider[10];

        private void Awake()
        {
            fsmController = GetComponent<EnemyFSMController>();
        }

        private void Start()
        {
            GameObject baseObj = GameObject.FindGameObjectWithTag("Base");

            if (baseObj != null)
            {
                baseTransform = baseObj.transform;
            }

            StartCoroutine(ScanRoutine());
        }

        public void SetupSpawnCenter(Vector3 towerPosition)
        {
            spawnPoint = towerPosition;

            UpdateRushDefaultTarget();

            if (moveTarget != null)
            {
                Vector3 initialDir = (moveTarget.position - transform.position).normalized;
                initialDir.y = 0;
                if (initialDir != Vector3.zero)
                {
                    transform.forward = initialDir;
                }
            }
        }

        private void Update()
        {
            if (enemyData == null || fsmController.currentState == EnemyState.Die) return;

            if (reChaseTimer > 0f)
            {
                reChaseTimer -= Time.deltaTime;
            }

            if (isTargetTracked && targetTransform != null)
            {
                float distanceToTarget = Vector3.Distance(transform.position, targetTransform.position);

                if (enemyData.enemyType == EnemyType.Patrol)
                {
                    if (distanceToTarget > activeTrackingRange)
                    {
                        targetLossTimer += Time.deltaTime;
                        if (targetLossTimer >= targetLossTimeout)
                        {
                            ForceReleaseTarget();
                        }
                    }
                    else
                    {
                        targetLossTimer = 0f;
                    }
                }
            }
        }

        private IEnumerator ScanRoutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(scanInterval);

                if (enemyData == null || fsmController.currentState == EnemyState.Die) continue;

                if (isTargetTracked && targetTransform != null)
                {
                    if (CheckTargetDead(targetTransform))
                    {
                        HandleTargetLoss();
                        continue;
                    }
                }

                float currentScanRange = isTargetTracked ? activeTrackingRange : chaseRange;
                Transform closestAlly = ScanClosestAlly(currentScanRange);

                float distanceFromTower = Vector3.Distance(new Vector3(spawnPoint.x, 0, spawnPoint.z),
                                                           new Vector3(transform.position.x, 0, transform.position.z));

                if (enemyData.enemyType == EnemyType.Patrol)
                {
                    if (isTargetTracked)
                    {
                        if (distanceFromTower > maxChaseRange || targetTransform == null)
                        {
                            ForceReleaseTarget();
                        }
                        else if (targetLossTimer == 0f)
                        {
                            moveTarget = targetTransform;
                        }
                    }
                    else if (closestAlly != null && reChaseTimer <= 0f)
                    {
                        if (distanceFromTower <= maxChaseRange)
                        {
                            ForceSelectTarget(closestAlly);
                        }
                    }
                }
                else if (enemyData.enemyType == EnemyType.Rush)
                {
                    if (isTargetTracked)
                    {
                        float distanceToTarget = targetTransform != null ? Vector3.Distance(transform.position, targetTransform.position) : float.MaxValue;
                        if (distanceToTarget > chaseRange || targetTransform == null)
                        {
                            isTargetTracked = false;
                            targetTransform = null;
                            UpdateRushDefaultTarget();
                        }
                        else
                        {
                            moveTarget = targetTransform;
                        }
                    }
                    else
                    {
                        if (closestAlly != null)
                        {
                            isTargetTracked = true;
                            targetTransform = closestAlly;
                            fsmController.ChangeState(EnemyState.Chase);
                        }
                        UpdateRushDefaultTarget();
                    }
                }
            }
        }

        private bool CheckTargetDead(Transform target)
        {
            if (target == null) return true;

            PlayerHp playerHp = target.GetComponent<PlayerHp>() ?? target.GetComponentInParent<PlayerHp>();
            if (playerHp != null) return playerHp.IsDead;

            NPCFSMController npcManger = target.GetComponent<NPCFSMController>() ?? target.GetComponentInParent<NPCFSMController>();
            if (npcManger != null) return npcManger.IsDead;

            return false;
        }

        private void HandleTargetLoss()
        {
            if (enemyData.enemyType == EnemyType.Patrol)
            {
                ForceReleaseTarget();
            }
            else if (enemyData.enemyType == EnemyType.Rush)
            {
                isTargetTracked = false;
                targetTransform = null;
                UpdateRushDefaultTarget();
                fsmController.ChangeState(EnemyState.Chase);
            }
        }

        private Transform ScanClosestAlly(float range)
        {
            int numColliders = Physics.OverlapSphereNonAlloc(transform.position, range, hitColliders);

            Transform closest = null;
            float minDistance = float.MaxValue;

            for (int i = 0; i < numColliders; i++)
            {
                Collider col = hitColliders[i];

                if (col.CompareTag("Player") || col.CompareTag("NPC"))
                {
                    Transform targetTf = col.transform;
                    if (CheckTargetDead(targetTf)) continue;

                    float dist = Vector3.Distance(transform.position, targetTf.position);
                    if (dist < minDistance)
                    {
                        minDistance = dist;
                        closest = targetTf;
                    }
                }
            }
            return closest;
        }

        public void ForceSelectTarget(Transform target)
        {
            if (isTargetTracked || target == null) return;
            isTargetTracked = true;
            targetTransform = target;
            moveTarget = targetTransform;
            targetLossTimer = 0f;
            fsmController.ChangeState(EnemyState.Chase);
        }

        private void ForceReleaseTarget()
        {
            isTargetTracked = false;
            targetTransform = null;
            moveTarget = null;
            targetLossTimer = 0f;
            reChaseTimer = reChaseCooldown;
            fsmController.ChangeState(EnemyState.Patrol);
            fsmController.SetNewPatrolTarget();
        }

        public void UpdateRushDefaultTarget()
        {
            if (isTargetTracked && targetTransform != null)
            {
                moveTarget = targetTransform;
            }
            else if (baseTransform != null)
            {
                moveTarget = baseTransform;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, chaseRange);
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, activeTrackingRange);
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(new Vector3(spawnPoint.x, transform.position.y, spawnPoint.z), maxChaseRange);
        }
    }
}