using Seokmin;
using System.Collections;
using TMPro;
using UnityEngine;

public class PlayerSpawnManager : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private PlayerHp playerHp;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private HealZone healZone;
    [SerializeField] private PlayerData playerData;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private GameObject playerObject;

    [Header("부활")]
    [SerializeField] private int reviveCost = 30;
    [SerializeField] private float reviveDelay = 5f;

    [Header("UI")]
    [SerializeField] private GameObject revivePanel;
    [SerializeField] private TMP_Text reviveText;

    private bool isRespawning;

    private void Start()
    {
        isRespawning = false;
        revivePanel.SetActive(false);
    }

    private void Update()
    {
        if (playerHp == null) return;

        if (playerHp.IsDead && !isRespawning)
        {
            StartCoroutine(RespawnCoroutine());
        }
    }

    private IEnumerator RespawnCoroutine()
    {
        isRespawning = true;

        if (playerData == null)
        {
            yield break;
        }

        if (!playerData.ConsumeGold(reviveCost))
        {
            isRespawning = false;
            GameOver();
            yield break;
        }

        if (revivePanel != null)
            revivePanel.SetActive(true);

        playerObject.SetActive(false);

        float timer = reviveDelay;

        while (timer > 0f)
        {
            if (reviveText != null)
            {
                reviveText.text = $"플레이어 사망 " +
                    $"\n{reviveCost}골드를 소모하여 부활합니다." +
                    $"\n{Mathf.CeilToInt(timer)}초 후 부활" +
                    $"\n골드가 없을시 패배";
            }

            timer -= Time.deltaTime;
            yield return null;
        }

        if (revivePanel != null)
            revivePanel.SetActive(false);

        if (characterController != null)
            characterController.enabled = false;

        playerTransform.position = healZone.RevivePosition;

        if (characterController != null)
            characterController.enabled = true;

        playerObject.SetActive(true);

        playerHp.Revive();

        isRespawning = false;
    }

    private void GameOver()
    {
        //Debug.Log("재화 부족 - 게임 오버");
        if (Seokmin.StageSceneManager.Instance != null)
        {
            Seokmin.StageSceneManager.Instance.LoadDefeatScene();
        }
    }
}