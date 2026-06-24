using Seokmin;
using UnityEngine;
using System.Collections;

public abstract class MagicBase : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] protected MagicData magicData;

    [Header("공격 대상")]
    [SerializeField] protected LayerMask damageLayerMask;

    protected float damage;
    protected float lifeTime;
    protected float cooldown;

    public float Cooldown => cooldown;

    protected GameObject player;
    protected Vector3 direction;

    private GameObject originPrefab;
    private Coroutine returnCoroutine;


    public void SetOriginPrefab(GameObject prefab)
    {
        originPrefab = prefab;
    }

    public virtual void Initialize(GameObject player, Vector3 direction, float bonusDamage)
    {
         ApplyMagicData();

        damage += bonusDamage;

        this.player = player;
        this.direction = direction.normalized;

        MagicVFXSpawner vfxSpawner = GetComponent<MagicVFXSpawner>();

        if (vfxSpawner != null)
        {
            vfxSpawner.Play();
        }

        if (returnCoroutine != null)
        {
            StopCoroutine(returnCoroutine);
        }

        returnCoroutine = StartCoroutine(ReturnAfterLifeTime());
    }
    protected void ReturnToPool()
    {
        if (returnCoroutine != null)
        {
            StopCoroutine(returnCoroutine);
            returnCoroutine = null;
        }

        if (originPrefab != null && MagicPoolManager.Instance != null)
        {
            MagicPoolManager.Instance.ReturnMagicDelay(originPrefab, gameObject, 0.2f);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    private IEnumerator ReturnAfterLifeTime()
    {
        yield return new WaitForSeconds(lifeTime);

        //Debug.Log($"마법 투사체 지속시간 종료, 풀로 반환");

        ReturnToPool();
    }

    protected virtual void ApplyMagicData()
    {
        if (magicData == null)
        {
            //Debug.LogWarning("MagicDataSO가 연결되지 않았습니다.");
            return;
        }

        damage = magicData.damage;
        lifeTime = magicData.lifeTime;
        cooldown = magicData.cooldown;
    }

    protected void ApplyDamage(Collider other)
    {
        //Debug.Log($"충돌 감지: {other.name}, Layer: {LayerMask.LayerToName(other.gameObject.layer)}");

        if (IsPlayerObject(other))
        {
            //Debug.Log("플레이어 오브젝트라 데미지 무시");
            return;
        }

        if (((1 << other.gameObject.layer) & damageLayerMask) == 0)
        {
            //Debug.Log($"데미지 레이어가 아님: {other.name}");
            return;
        }

        if (other.TryGetComponent<IDamageable>(out var damageable))
        {
            int finalDamage = Mathf.RoundToInt(damage);

            damageable.TakeDamage(finalDamage);
            //Debug.Log($"{other.name}에게 {finalDamage} 데미지");
        }
        //else
        //{
        //    Debug.Log($"IDamageable 없음: {other.name}");
        //}
    }
    protected bool IsPlayerObject(Collider other)
    {
        return player != null && other.transform.root == player.transform.root;
    }
}