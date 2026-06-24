using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Transform target;
    private int damage;
    private float speed;
    private bool isLaunched = false;
    private bool isHit = false;

    public void Launch(Transform _target, int _damage, float _speed)
    {
        target = _target;
        damage = _damage;
        speed = _speed;
        isLaunched = true;
        isHit = false;
    }

    private void Update()
    {
        if (!isLaunched || isHit) return;

        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 targetCenterPos = target.position + Vector3.up * 0.5f;
        Vector3 dir = targetCenterPos - transform.position;
        float distanceToTarget = dir.magnitude;
        float moveDistance = speed * Time.deltaTime;

        if (distanceToTarget <= moveDistance || distanceToTarget < 0.2f)
        {
            ProcessHit(target.gameObject);
            return;
        }

        transform.position += dir.normalized * moveDistance;
        transform.forward = dir.normalized;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isHit) return;
        ProcessHit(other.gameObject);
    }

    private void ProcessHit(GameObject hitObj)
    {
        if (isHit) return;
        isHit = true;

        IDamageable damageable = hitObj.GetComponentInParent<IDamageable>();

        if (damageable != null)
        {
            //Debug.Log($"[타워 공격] {hitObj.name}에게 {damage}의 데미지");
            damageable.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}