using System;
using UnityEngine;

namespace Seokmin
{
    public class NPCSpawnManager : MonoBehaviour, IInteractable
    {
        public static NPCSpawnManager Instance { get; private set; }

        [Header("NPC 설정")]
        [SerializeField] private GameObject npcPrefab;
        [SerializeField] private NPCData npcData;
        [SerializeField] private PlayerData playerData;

        [Header("배치 슬롯 (최대 4개)")]
        [SerializeField] private Transform[] spawnSlots;

        private GameObject[] deployedNPCs;

        public static event Action<int> OnNPCTowerDeployed;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);

            deployedNPCs = new GameObject[spawnSlots.Length];
            for (int i = 0; i < spawnSlots.Length; i++)
            {
                deployedNPCs[i] = Instantiate(npcPrefab, spawnSlots[i].position, spawnSlots[i].rotation);
                deployedNPCs[i].SetActive(false);
            }
        }

        public void Interact(GameObject interactor)
        {
            int slot = GetEmptySlot();
            if (slot == -1)
            {
                //Debug.Log("모든 슬롯이 차 있습니다.");
                SoundManager.Instance.PlaySFX("Return", transform.position);
                return;
            }

            if (!playerData.ConsumeGold(npcData.hireGold))
            {
                SoundManager.Instance.PlaySFX("Return", transform.position);
                return;
            }

            deployedNPCs[slot].transform.position = spawnSlots[slot].position;
            deployedNPCs[slot].SetActive(true);

            SoundManager.Instance.PlaySFX("TowerBuilding", transform.position);

            deployedNPCs[slot].GetComponent<NPCFSMController>().Reinit();

            OnNPCTowerDeployed?.Invoke(GetDeployedCount());
        }

        private int GetEmptySlot()
        {
            for (int i = 0; i < deployedNPCs.Length; i++)
            {
                if (!deployedNPCs[i].activeSelf) return i;
            }
            return -1;
        }

        private int GetDeployedCount()
        {
            int count = 0;
            for (int i = 0; i < deployedNPCs.Length; i++)
            {
                if (deployedNPCs[i].activeSelf) count++;
            }
            return count;
        }
    }
}