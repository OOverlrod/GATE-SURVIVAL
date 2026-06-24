using UnityEngine;

namespace Seokmin
{
    public class BaseHealth : MonoBehaviour, IDamageable, IInteractable
    {
        [Header("본진 체력")]
        [SerializeField] private int maxHealth = 1000;
        [SerializeField] private int currentHealth;

        [Header("수리 비용 및 수치")]
        [SerializeField] private int repairGold = 0;
        [SerializeField] private int repairAmount = 200;

        private bool isDestroyed = false;
        public int MaxHealth => maxHealth;
        public int CurrentHealth => currentHealth;

        private void Start()
        {
            currentHealth = maxHealth;
        }

        public void TakeDamage(int damage)
        {
            if (isDestroyed) return;

            currentHealth -= damage;
            Debug.Log($"[본진] 본진이 공격받고 있습니다. 남은 체력 : {currentHealth}/{maxHealth}");

            if (currentHealth <= 0)
            {
                BaseDestroy();
            }
        }

        public void Interact(GameObject interactor)
        {
            if (isDestroyed)
            {
                Debug.Log("[본진] 이미 본진이 파괴되었습니다. 수리 불가");
                return;
            }
            if (currentHealth >= maxHealth)
            {
                SoundManager.Instance.PlaySFX("Return", transform.position);

                Debug.Log("[본진] 이미 본진의 체력이 최대치입니다. 수리 불필요");
                return;
            }
            if (interactor.CompareTag("Player"))
            {
                PlayerHp player = interactor.GetComponent<PlayerHp>();

                if (player != null && player.playerData != null)
                {
                    if (player.playerData.ConsumeGold(repairGold))
                    {
                        currentHealth = Mathf.Min(currentHealth + repairAmount, maxHealth);

                        SoundManager.Instance.PlaySFX("BaseRepair", transform.position);

                        Debug.Log($"[본진 수리] 본진을 수리했습니다. 남은 골드 : {player.playerData.Gold}");
                        Debug.Log($"[본진 수리] 현재 본진 체력 : {currentHealth} / {maxHealth}");
                    }
                }
            }
        }

        private void BaseDestroy()
        {
            isDestroyed = true;
            currentHealth = 0;

            Debug.Log($"[본진 파괴] 본진이 무너졌습니다. 게임 오버");
            if (StageSceneManager.Instance != null)
            {
                StageSceneManager.Instance.LoadDefeatScene();
            }
            // TODO :: 이후 씬 전환이나 게임 오버 연출하기
        }
    }
}