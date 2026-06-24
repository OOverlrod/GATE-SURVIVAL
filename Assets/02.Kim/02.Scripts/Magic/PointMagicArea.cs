using Seokmin;
using UnityEngine;

public class PointMagicArea : MagicBase
{
    /*[Header("지속 데미지 간격")]// 지점마법 개편 으로 인해 주석처리
    [SerializeField] private float damageInterval = 1f; // 데미지 간격
    */

    private PointMagicData PointData => magicData as PointMagicData;

    public int FinalDamage => Mathf.RoundToInt(damage);
    public LayerMask DamageLayerMask => damageLayerMask;
    public float DamageRadius => PointData != null ? PointData.explosionRadius : 0f;

    public override void Initialize(GameObject player, Vector3 direction, float bonusDamage)
    {
        base.Initialize(player, direction, bonusDamage);

        if (PointData == null)
        {
            Debug.LogError("PointMagicData가 연결되지 않았습니다.");
            return;
        }

        //StartCoroutine(DamageOverTimeCoroutine());// 지점마법 개편 으로 인해 주석처리
    }

    /*private IEnumerator DamageOverTimeCoroutine() // 지속 데미지 코루틴 // 지점마법 개편 으로 인해 주석처리
    {
        float timer = 0f;

        while (timer < lifeTime)
        {
            DamageArea();

            yield return new WaitForSeconds(damageInterval);

            timer += damageInterval;
        }
    }

    private void DamageArea()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, PointData.explosionRadius);

        foreach (Collider hit in hits)
        {
            ApplyDamage(hit);
        }
    }*/

    private void OnDrawGizmosSelected()
    {
        if (PointData == null) return;

        Gizmos.DrawWireSphere(transform.position, PointData.explosionRadius);
    }
}
