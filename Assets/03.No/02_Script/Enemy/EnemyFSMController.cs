using UnityEngine;
using UnityEngine.AI;

namespace Seokmin
{
    public class EnemyFSMController : MonoBehaviour
    {
        [Header("현재 적 상태")]
        public EnemyState currentState = EnemyState.Idle;

        [Header("적 데이터 SO")]
        public EnemyData enemyData;

        [Header("공격 및 정찰 설정")]
        [SerializeField] public float attackRange = 1.5f;
        [SerializeField] public float attackCooldown = 1.5f;
        [SerializeField] private float patrolRadius = 10f;
        [SerializeField] private float wayPointRange = 0.7f;
        [SerializeField] private float attackMargin = 0.3f;
        [SerializeField] private float minUpdateDistance = 0.5f;
        
        private float nextDestinationUpdateTime = 0f;
        [Header("Enemy 업데이트 연산")]
        [SerializeField] private float destinationUpdateInterval = 0.2f;

        public float lastAttackTime = 0f;
        private Vector3 nextPatrolPoint;
        private Vector3 lastTargetPosition;
        private bool targetIsStatic;

        private CapsuleCollider myCollider;
        private EnemyTargetScanner scanner;
        private NavMeshAgent agent;
        private Animator animator;

        private static readonly int HashWalking = Animator.StringToHash("isWalking");
        private static readonly int HashRunning = Animator.StringToHash("isRunning");
        private static readonly int HashAttacking = Animator.StringToHash("isAttacking");
        private static readonly int HashDie = Animator.StringToHash("Die");
        private static readonly int HashHit = Animator.StringToHash("Hit");

        public bool isStunned = false;

        private void Awake()
        {
            myCollider = GetComponent<CapsuleCollider>();
            scanner = GetComponent<EnemyTargetScanner>();
            animator = GetComponentInChildren<Animator>();
            agent = GetComponent<NavMeshAgent>();
        }

        private void Start()
        {
            if (enemyData == null) return;

            agent.speed = enemyData.currentMoveSpeed;
            if (agent.acceleration < 30f) agent.acceleration = 30f;
            agent.stoppingDistance = 0f;

            InitInitialState();
        }

        private void InitInitialState()
        {
            if (enemyData == null) return;

            if (enemyData.enemyType == EnemyType.Patrol)
            {
                ChangeState(EnemyState.Patrol);
                SetNewPatrolTarget();
            }
            else
            {
                ChangeState(EnemyState.Chase);
                UpdateChaseDestination(true);
            }
        }

        // ───────────────────────────────────────────
        private void Update()
        {
            if (currentState == EnemyState.Die) return;

            // [비헤이비어 트리] 가 담당할 거라 제어권 넘기기 시작 1
            //CheckAttackDistance();
            //HandleStateBehavior();
        }

        private void CheckAttackDistance()
        {
            if (scanner.moveTarget == null || currentState == EnemyState.Patrol)
            {
                if (currentState == EnemyState.Attack && scanner.moveTarget == null)
                    ChangeState(enemyData.enemyType == EnemyType.Patrol ? EnemyState.Patrol : EnemyState.Chase);
                return;
            }

            float distToSurface = GetDistanceToTargetSurface();

            if (currentState == EnemyState.Chase && distToSurface <= attackRange + 0.5f)
                ChangeState(EnemyState.Attack);
            else if (currentState == EnemyState.Attack && distToSurface > attackRange + attackMargin)
                ChangeState(EnemyState.Chase);
        }

        public float GetDistanceToTargetSurface()
        {
            if (scanner.moveTarget == null) return float.MaxValue;

            Collider targetCollider = scanner.moveTarget.GetComponent<BoxCollider>();
            if (targetCollider == null)
                return Vector3.Distance(transform.position, scanner.moveTarget.position);

            Vector3 closestPoint = Physics.ClosestPoint(
                transform.position,
                targetCollider,
                targetCollider.transform.position,
                targetCollider.transform.rotation
            );

            return Vector3.Distance(transform.position, closestPoint);
        }

        private void HandleStateBehavior()
        {
            if (enemyData == null) return;

            switch (currentState)
            {
                case EnemyState.Idle:
                    break;

                case EnemyState.Patrol:
                    HandlePatrol();
                    break;

                case EnemyState.Chase:
                    UpdateChaseDestination(false);
                    break;

                case EnemyState.Attack:
                    HandleAttack();
                    break;
            }
        }

        public void HandlePatrol()
        {
            if (agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh)
            {
                return;
            }

            if (enemyData.enemyType == EnemyType.Patrol && !scanner.isTargetTracked)
            {
                if (!agent.pathPending && agent.remainingDistance <= wayPointRange)
                    SetNewPatrolTarget();
            }
        }

        public void HandleAttack()
        {
            if (scanner.moveTarget == null) return;

            if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }

            Vector3 attackDir = (scanner.moveTarget.position - transform.position).normalized;
            attackDir.y = 0f;
            if (attackDir != Vector3.zero)
                transform.forward = attackDir;

            IDamageable target = scanner.moveTarget.GetComponentInParent<IDamageable>();
            if (target != null)
                target.TakeDamage(enemyData.currentAttack);

            SoundManager.Instance.PlaySFX("EnemyAttack", transform.position);

            lastAttackTime = Time.time;

            if (animator != null) animator.SetBool(HashAttacking, true);
        }

        public void UpdateChaseDestination(bool forceUpdate)
        {
            if (isStunned) return;
            if (agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh) return;
            if (scanner.moveTarget == null) return;

            if (agent.isStopped) agent.isStopped = false;

            Vector3 currentTargetPos = GetEffectiveTargetPosition(scanner.moveTarget);

            if (!forceUpdate)
            {
                if (Time.time < nextDestinationUpdateTime) return;
                if (!targetIsStatic &&
                    Vector3.Distance(currentTargetPos, lastTargetPosition) < minUpdateDistance)
                    return;
            }

            if (agent.isOnNavMesh)
            {
                nextDestinationUpdateTime = Time.time + destinationUpdateInterval + Random.Range(0f, 0.1f);
                lastTargetPosition = currentTargetPos;
                agent.SetDestination(currentTargetPos);
            }
        }

        private Vector3 GetEffectiveTargetPosition(Transform target)
        {
            BoxCollider box = target.GetComponent<BoxCollider>();
            if (box == null) return target.position;

            Vector3 closestPoint = Physics.ClosestPoint(
                transform.position, box, target.position, target.rotation);

            Vector3 dirFromTarget = (closestPoint - target.position);
            dirFromTarget.y = 0f;

            if (dirFromTarget == Vector3.zero) return closestPoint;

            return closestPoint;
        }

        public void SetNewPatrolTarget()
        {
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            float radius = Random.Range(0f, patrolRadius);
            Vector3 randomPoint = scanner.spawnPoint + new Vector3(
                Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);

            NavMeshHit hit;
            nextPatrolPoint = NavMesh.SamplePosition(randomPoint, out hit, patrolRadius, NavMesh.AllAreas)
                ? hit.position
                : scanner.spawnPoint;

            if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
            {
                agent.speed = enemyData.moveSpeed;
                agent.stoppingDistance = 0f;
                agent.SetDestination(nextPatrolPoint);
            }
        }

        public void ChangeState(EnemyState newState)
        {
            if (currentState == newState || currentState == EnemyState.Die) return;

            currentState = newState;

            UpdateAgentForState();
            UpdateAnimatorForState();

            if (currentState == EnemyState.Die)
                HandleDeath();
        }

        private void UpdateAgentForState()
        {
            if (agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh) return;

            switch (currentState)
            {
                case EnemyState.Attack:
                case EnemyState.Idle:
                    agent.isStopped = true;
                    agent.ResetPath();
                    break;

                case EnemyState.Chase:
                    agent.isStopped = false;
                    targetIsStatic = scanner.moveTarget != null &&
                     scanner.moveTarget.CompareTag("Base");
                    agent.stoppingDistance = attackRange;
                    break;

                default:
                    agent.isStopped = false;
                    agent.stoppingDistance = 0f;
                    break;
            }
        }

        private void UpdateAnimatorForState()
        {
            if (animator == null) return;

            animator.SetBool(HashWalking, false);
            animator.SetBool(HashRunning, false);
            animator.SetBool(HashAttacking, false);

            switch (currentState)
            {
                case EnemyState.Patrol: animator.SetBool(HashWalking, true); break;
                case EnemyState.Chase: animator.SetBool(HashRunning, true); break;
                case EnemyState.Attack: animator.SetBool(HashAttacking, true); break;
                case EnemyState.Die: animator.SetBool(HashDie, true); break;
            }
        }

        public bool TriggerHit()
        {
            if (currentState == EnemyState.Attack) return false;
            if (currentState == EnemyState.Die) return false;

            if (animator != null)
            {
                animator.ResetTrigger(HashHit);
                animator.SetTrigger(HashHit);
            }

            return true;
        }

        private void HandleDeath()
        {
            if (TryGetComponent<Rigidbody>(out var rb))
            {
                rb.linearVelocity = Vector3.zero;
                rb.isKinematic = true;
            }

            if (agent != null) agent.enabled = false;

            if (myCollider != null) myCollider.isTrigger = true;
        }

        public void StartAttackReset(float delay)
        {
            StartCoroutine(ResetAttackRoutine(delay));
        }

        private System.Collections.IEnumerator ResetAttackRoutine(float delay)
        {
            yield return new WaitForSeconds(delay);
            ChangeState(EnemyState.Chase);
        }

        private void OnDrawGizmosSelected()
        {
            if (enemyData == null) return;
            if (scanner == null) scanner = GetComponent<EnemyTargetScanner>();
            if (scanner == null) return;

            if (enemyData.enemyType == EnemyType.Patrol)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(scanner.spawnPoint, patrolRadius);
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(scanner.spawnPoint, scanner.maxChaseRange);
            }

            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(transform.position, attackRange);

            if (currentState == EnemyState.Patrol)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(transform.position, nextPatrolPoint);
                Gizmos.DrawWireSphere(nextPatrolPoint, 0.3f);
            }
        }
    }
}