using System.Collections;
using UnityEngine;

public class HealZone : MonoBehaviour
{
    [Header("Heal")]
    [SerializeField] private int healAmount = 5;
    [SerializeField] private float healInterval = 1f;

    [Header("Revive")]
    [SerializeField] private Transform revivePoint;

    public Vector3 RevivePosition
    {
        get
        {
            if (revivePoint != null)
                return revivePoint.position;

            return transform.position;
        }
    }

    private PlayerHp currentTarget;
    private Coroutine healCoroutine;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerHp>(out var playerHp))
        {
            currentTarget = playerHp;

            if (!playerHp.IsDead)
            {
                healCoroutine = StartCoroutine(HealCoroutine(playerHp));
            }
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (healCoroutine != null) return;

        if (other.TryGetComponent<PlayerHp>(out var playerHp))
        {
            currentTarget = playerHp;

            if (!playerHp.IsDead && !playerHp.IsFullHealth)
            {
                healCoroutine = StartCoroutine(HealCoroutine(playerHp));
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<PlayerHp>(out var playerHp))
        {
            if (playerHp == currentTarget)
            {
                StopHealCoroutine();
                currentTarget = null;
            }
        }
    }
    private IEnumerator HealCoroutine(PlayerHp playerHp)
    {
        //Debug.Log("회복 코루틴 시작");
        while (playerHp != null && !playerHp.IsDead && !playerHp.IsFullHealth)
        {
            playerHp.Heal(healAmount);
            yield return new WaitForSeconds(healInterval);
        }

        //Debug.Log("회복 코루틴 종료");
        healCoroutine = null;
    }

    private void StopHealCoroutine()
    {
        if (healCoroutine != null)
        {
            StopCoroutine(healCoroutine);
            healCoroutine = null;
        }
    }
}