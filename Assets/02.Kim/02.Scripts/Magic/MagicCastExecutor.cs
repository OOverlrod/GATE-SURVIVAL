using Seokmin;
using UnityEngine;

public class MagicCastExecutor : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private PlayerData playerData;
    [SerializeField] private MagicAimRaycast magicAimRaycast;

    private void Awake()
    {
        CheckConnection();
    }
    public void CastSingleMagic(MagicData magicData, System.Action<float> startCooldown) // 단일 마법 시전
    {
        if (magicAimRaycast == null) return;
        if (magicData == null) return;
        if (magicData.projectilePrefab == null)
        {
            //Debug.LogError($"{magicData.name}에 Projectile Prefab이 연결되지 않았습니다.");
            return;
        }

        Vector3 spawnPos = magicAimRaycast.GetMagicSpawnPosition();
        Vector3 direction = magicAimRaycast.GetSingleMagicDirection();

        GameObject magicObj = MagicPoolManager.Instance.GetMagic
            (magicData.projectilePrefab, spawnPos, Quaternion.LookRotation(direction));

        SoundManager.Instance?.PlaySFX("Single", spawnPos);

        if (magicObj.TryGetComponent<MagicBase>(out var magic))
        {
            magic.SetOriginPrefab(magicData.projectilePrefab);
            magic.Initialize(gameObject, direction, GetPlayerAttackBonus());
        }
        float finalCooldown = GetFinalCooldown(magicData.cooldown);
        startCooldown?.Invoke(finalCooldown);
    }
    public void CastPiercingMagic(MagicData magicData, System.Action<float> startCooldown) // 관통 마법 시전
    {
        if (magicAimRaycast == null) return;
        if (magicData == null) return;
        if (magicData.projectilePrefab == null)
        {
            //Debug.LogError($"{magicData.name}에 Projectile Prefab이 연결되지 않았습니다.");
            return;
        }

        Vector3 spawnPos = magicAimRaycast.GetMagicSpawnPosition();
        Vector3 direction = magicAimRaycast.GetPiercingMagicDirection();

        GameObject magicObj = MagicPoolManager.Instance.GetMagic
            (magicData.projectilePrefab, spawnPos, Quaternion.LookRotation(direction));

        SoundManager.Instance?.PlaySFX("Piercing", spawnPos);

        if (magicObj.TryGetComponent<MagicBase>(out var magic))
        {
            magic.SetOriginPrefab(magicData.projectilePrefab);
            magic.Initialize(gameObject, direction, GetPlayerAttackBonus());
        }

        float finalCooldown = GetFinalCooldown(magicData.cooldown);
        startCooldown?.Invoke(finalCooldown);
    }
    public void CastPointMagic(PointMagicData pointMagicData, System.Action<float> startCooldown) // 지점 마법 시전
    {
        if (magicAimRaycast == null) return;
        if (pointMagicData == null) return;
        if (pointMagicData.projectilePrefab == null)
        {
            //Debug.LogError($"{pointMagicData.name}에 지점 마법 프리팹이 연결되지 않았습니다.");
            return;
        }

        if (!magicAimRaycast.TryGetPointMagicPosition(out Vector3 point))
        {
            //Debug.Log("지점 마법을 사용할 위치를 찾지 못했습니다.");
            return;
        }

        GameObject magicObj = MagicPoolManager.Instance.GetMagic
            (pointMagicData.projectilePrefab, point, Quaternion.identity);

        SoundManager.Instance?.PlaySFX("PointMagic", transform.position);

        if (magicObj.TryGetComponent<PointMagicArea>(out var pointMagic))
        {
            pointMagic.SetOriginPrefab(pointMagicData.projectilePrefab);
            pointMagic.Initialize(gameObject, Vector3.zero, GetPlayerAttackBonus());
        }

        float finalCooldown = GetFinalCooldown(pointMagicData.cooldown);
        startCooldown?.Invoke(finalCooldown);
    }
    public void CastPointMagicAtPosition( PointMagicData pointMagicData, Vector3 point, System.Action<float> startCooldown) // 지점 마법 특정 위치 시전
    {
        if (pointMagicData == null) return;
        if (pointMagicData.projectilePrefab == null) return;

        GameObject magicObj = MagicPoolManager.Instance.GetMagic
            ( pointMagicData.projectilePrefab, point, Quaternion.identity );

        SoundManager.Instance?.PlaySFX("PointMagic", transform.position);

        if (magicObj.TryGetComponent<PointMagicArea>(out var pointMagic))
        {
            pointMagic.SetOriginPrefab(pointMagicData.projectilePrefab);
            pointMagic.Initialize(gameObject, Vector3.zero, GetPlayerAttackBonus());
        }

        float finalCooldown = GetFinalCooldown(pointMagicData.cooldown);
        startCooldown?.Invoke(finalCooldown);
    }
    private float GetFinalCooldown(float baseCooldown) // 플레이어의 쿨다운 감소 효과를 적용한 최종 쿨다운 계산
    {
        if (playerData == null)
        {
            return baseCooldown;
        }
        float reductionRate = playerData.currentCooldownReduction;

        reductionRate = Mathf.Clamp(reductionRate, 0f, 0.9f);

        float finalCooldown = baseCooldown * (1f - reductionRate);

        //Debug.Log($"기본 쿨타임: {baseCooldown}, 감소율: {reductionRate}, 최종 쿨타임: {finalCooldown}");

        return finalCooldown;
    }
    private float GetPlayerAttackBonus()// 플레이어 공격력 보너스 계산
    {
        if (playerData == null)
        {
            return 0f;
        }

        return playerData.currentAttack;
    }
    private void CheckConnection() // 필수 참조 연결 여부 확인
    {
        if (playerData == null)
        {
            Debug.LogError("PlayerData가 연결되지 않았습니다.");
        }
        if (magicAimRaycast == null)
        {
            Debug.LogError("MagicAimRaycast가 연결되지 않았습니다.");
        }
    }
}
