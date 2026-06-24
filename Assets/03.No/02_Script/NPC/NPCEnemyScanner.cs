using UnityEngine;

namespace Seokmin
{
    public class NPCEnemyScanner : MonoBehaviour
    {
        [HideInInspector] public Transform targetEnemy;
        private NPCFSMController fsmController;

        private void Awake()
        {
            fsmController = GetComponent<NPCFSMController>();
        }

        private void Update()
        {
            if (fsmController.currentState == NPCState.Die || fsmController.NpcData == null) return;

            FindClosestEnemy();

            if (targetEnemy != null)
            {
                if (fsmController.currentState == NPCState.Idle)
                    fsmController.ChangeState(NPCState.Attack);
            }
            else
            {
                if (fsmController.currentState == NPCState.Attack)
                    fsmController.ChangeState(NPCState.Idle);
            }
        }

        private void FindClosestEnemy()
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

            float closestDistance = fsmController.NpcData.currentAttackRange;
            Transform closestEnemy = null;

            foreach (GameObject enemy in enemies)
            {
                EnemyFSMController enemyFSM = enemy.GetComponent<EnemyFSMController>();
                if (enemyFSM != null && enemyFSM.currentState == EnemyState.Die) continue;

                float distance = Vector3.Distance(transform.position, enemy.transform.position);

                if (distance <= closestDistance)
                {
                    closestDistance = distance;
                    closestEnemy = enemy.transform;
                }
            }

            targetEnemy = closestEnemy;
        }
    }
}