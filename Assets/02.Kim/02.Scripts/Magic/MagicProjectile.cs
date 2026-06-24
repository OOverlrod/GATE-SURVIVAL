using Seokmin;
using UnityEngine;

public class MagicProjectile : MagicBase
{
    [Header("Projectile")]
    private float speed;

    [Header("Hit Layer")]
    [SerializeField] private LayerMask blockLayerMask;

    public override void Initialize(GameObject player, Vector3 direction, float bonusDamage)
    {
        base.Initialize(player, direction, bonusDamage);

        if (magicData != null)
        {
            speed = magicData.speed;
        }
    }

    private void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        //Debug.Log($"Trigger 들어옴: {other.name}, Layer: {LayerMask.LayerToName(other.gameObject.layer)}");
        if (IsPlayerObject(other))
        {
            return;
        }

        if (other.TryGetComponent<MagicBase>(out _))
        {
            return;
        }

        ApplyDamage(other);

        if (magicData != null && magicData.MagicType == MagicType.Single)
        {
            SoundManager.Instance?.PlaySFX("SingleHit", transform.position);
        }

        //Debug.Log($"Block 체크 대상: {other.name}, Layer: {LayerMask.LayerToName(other.gameObject.layer)}");
        //Debug.Log($"blockLayerMask 값: {blockLayerMask.value}");

        if (IsInLayerMask(other.gameObject, blockLayerMask))
        {
            //Debug.Log($"{other.name}에 충돌, 마법 투사체 풀로 반환");
            ReturnToPool();
        }
        //else
        //{
        //    Debug.Log($"{other.name}는 blockLayerMask에 포함 안 됨");
        //}
    }

    private bool IsInLayerMask(GameObject obj, LayerMask layerMask)
    {
        return (layerMask.value & (1 << obj.layer)) != 0;
    }

}
