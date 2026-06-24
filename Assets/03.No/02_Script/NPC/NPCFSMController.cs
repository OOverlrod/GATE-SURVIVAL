using UnityEngine;

namespace Seokmin
{
    public enum NPCState
    {
        Idle,
        Attack,
        Die
    }

    public class NPCFSMController : MonoBehaviour, IDamageable
    {
        [Header("현재 NPC 상태")]
        public NPCState currentState = NPCState.Idle;

        [Header("NPC 데이터 SO")]
        [SerializeField] private NPCData npcData;

        [Header("플레이어 데이터 SO")]
        [SerializeField] private PlayerData playerData;

        [Header("투사체 설정")]
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float projectileSpeed = 40f;
        [SerializeField] private float attackCooldown = 2f;

        private int currentHealth;
        private float attackTimer = 0f;

        private NPCEnemyScanner scanner;
        private Collider myCollider;

        public NPCData NpcData => npcData;
        public bool IsDead => currentHealth <= 0 || currentState == NPCState.Die;
        private bool isDataInitialized = false;

        private void Awake()
        {
            myCollider = GetComponent<Collider>();
            scanner = GetComponent<NPCEnemyScanner>();
        }

        private void Start()
        {
            InitializeData();
        }

        private void InitializeData()
        {
            if (npcData != null)
            {
                npcData = Instantiate(npcData);
                npcData.Init();
                currentHealth = npcData.currentMaxHealth;
            }
        }

        public void Reinit()
        {
            if (!isDataInitialized)
            {
                npcData = Instantiate(npcData);
                npcData.Init();
                isDataInitialized = true;
            }

            currentHealth = npcData.currentMaxHealth;
            if (myCollider != null) myCollider.enabled = true;

            ChangeState(NPCState.Idle);
        }

        private void Update()
        {
            if (currentState == NPCState.Die) return;

            if (scanner.targetEnemy != null)
            {
                attackTimer += Time.deltaTime;
            }
            else
            {
                attackTimer = attackCooldown;
            }

            HandleBehavior();
        }

        private void HandleBehavior()
        {
            if (currentState != NPCState.Attack) return;
            if (scanner.targetEnemy == null) return;

            if (attackTimer >= attackCooldown)
            {
                FireProjectile();
                attackTimer = 0f;
            }
        }

        private void FireProjectile()
        {
            if (projectilePrefab == null || scanner.targetEnemy == null) return;

            Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
            GameObject projGo = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);

            if (projGo.TryGetComponent<Projectile>(out var projectile))
            {
                projectile.Launch(scanner.targetEnemy, npcData.currentAttack, projectileSpeed);
            }

            SoundManager.Instance.PlaySFX("TowerAttack", transform.position);
        }

        public void Interact(GameObject interactor)
        {
            if (npcData == null || !npcData.CanUpgrade()) return;
            if (!playerData.ConsumeGold(npcData.upgradeGold)) return;

            npcData.Upgrade();
            currentHealth = Mathf.Min(currentHealth + npcData.upgradeHealthBonus, npcData.currentMaxHealth);
        }

        public void TakeDamage(int damage)
        {
            if (currentState == NPCState.Die) return;

            currentHealth -= damage;
            //Debug.Log($"[NPC 타워] 타워가 공격받고 있습니다 / 현재 타워 체력 : {currentHealth}");

            if (currentHealth <= 0)
            {
                ChangeState(NPCState.Die);
                SoundManager.Instance.PlaySFX("TowerDestroy", transform.position);
            }
        }

        public void ChangeState(NPCState newState)
        {
            currentState = newState;
            if (currentState == NPCState.Die)
            {
                if (myCollider != null) myCollider.enabled = false;
                gameObject.SetActive(false);
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (npcData == null) return;

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, npcData.currentAttackRange);
        }
    }
}