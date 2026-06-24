using Seokmin;
using UnityEngine;

public class MagicImpactDamage : MonoBehaviour
{
    [Header("지점 마법 SO")]
    [SerializeField] private PointMagicData pointMagicData;

    [Header("플레이어 데이터 SO")]
    [SerializeField] private PlayerData playerData;

    [Header("공격 대상")]
    [SerializeField] private LayerMask targetLayer;

    [Header("폭발 발생 기준 Layer")]
    [SerializeField] private LayerMask impactLayer;

    private bool hasAppliedDamage;

    private void OnTriggerEnter(Collider other)
    {
        if (((1 << other.gameObject.layer) & impactLayer) == 0)
            return;

        ApplyDamage(transform.position);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (((1 << collision.gameObject.layer) & impactLayer) == 0)
            return;

        Vector3 hitPoint = collision.contacts.Length > 0
            ? collision.contacts[0].point
            : transform.position;

        ApplyDamage(hitPoint);
    }

    private void ApplyDamage(Vector3 damagePoint)
    {
        if (hasAppliedDamage) return;
        if (pointMagicData == null) return;

        hasAppliedDamage = true;

        SoundManager.Instance?.PlaySFX("MeteorBoom", damagePoint);

        DamageGizmoDebugger.AddGizmo
            ( damagePoint, pointMagicData.explosionRadius );

        int bonusDamage = playerData != null ? playerData.currentAttack : 0;
        int finalDamage = Mathf.RoundToInt(pointMagicData.damage) + bonusDamage;

        Collider[] hits = Physics.OverlapSphere
            (damagePoint, pointMagicData.explosionRadius, targetLayer );

        //Debug.Log($"폭발 위치 : {damagePoint}");
        //Debug.Log($"범위 내 감지된 대상 수 : {hits.Length}");

        foreach (Collider hit in hits)
        {
            //Debug.Log($"감지됨 : {hit.name}");

            IDamageable target = hit.GetComponentInParent<IDamageable>();

            if (target != null)
            {
                //Debug.Log($"{hit.name} 에게 {finalDamage} 데미지");

                target.TakeDamage(finalDamage);
            }
        }
    }
}