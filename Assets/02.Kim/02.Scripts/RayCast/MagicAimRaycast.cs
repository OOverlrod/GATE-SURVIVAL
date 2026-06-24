using UnityEngine;

public class MagicAimRaycast : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private Camera aimCamera;
    [SerializeField] private Transform magicSpawnPoint; // 손 위치

    [Header("Raycast 거리")]
    [SerializeField] private float aimDistance = 100f;
    [SerializeField] private LayerMask aimLayerMask;

    [Header("단일 마법 방향 보정")]
    [SerializeField] private float singleMagicMinAimDistance = 2f;
    [SerializeField] private float singleMagicCorrection = 0.3f;
    [SerializeField] private Transform playerTransform;

    [Header("지점 마법 최대 거리")]
    [SerializeField] private Transform player;
    [SerializeField] private float maxPointMagicDistance = 10f;

    [Header("Raycast 바닥 체크")]
    [SerializeField] private LayerMask groundLayerMask;
    [SerializeField] private float groundCheckHeight = 20f;
    [SerializeField] private float groundCheckDistance = 50f;
    [SerializeField] private float pointMagicOffsetY = 0.1f;

    [Header("Raycast 표시")]
    [SerializeField] private bool showDebugRay = true;

    private void Awake()
    {
        if (aimCamera == null)
        {
            Debug.LogError("Aim Camera가 연결되지 않았습니다.");
        }

        if (magicSpawnPoint == null)
        {
            Debug.LogError("Magic Spawn Point가 연결되지 않았습니다.");
        }
    }

    private void Update()
    {
        if (showDebugRay)
        {
            DrawAimDebug();
        }
    }
    private void DrawAimDebug()// 조준 디버그 레이 표시 함수
    {
        if (aimCamera == null || magicSpawnPoint == null) return;

        Vector3 targetPoint = GetAimPoint();

        Vector3 spawnPosition = magicSpawnPoint.position;
        Vector3 magicDirection = (targetPoint - spawnPosition).normalized;
        float magicDistance = Vector3.Distance(spawnPosition, targetPoint);

        Debug.DrawRay(spawnPosition, magicDirection * magicDistance, Color.blue);
    }
    public Vector3 GetAimPoint()// 조준 지점 계산 함수
    {
        if (aimCamera == null)
        {
            return transform.position + transform.forward * aimDistance;
        }

        Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit, aimDistance, aimLayerMask))
        {
            Debug.DrawRay(ray.origin, ray.direction * hit.distance, Color.red);
            return hit.point;
        }

        Debug.DrawRay(ray.origin, ray.direction * aimDistance, Color.green);
        return ray.origin + ray.direction * aimDistance;
    }
    public Vector3 GetMagicSpawnPosition()// 마법 발사 위치 반환 함수 - 마법이 발사될 위치를 반환
    {
        return magicSpawnPoint.position;
    }
    public Vector3 GetSingleMagicDirection()// 단일 마법 발사 방향 계산 함수 - 마법 발사 위치에서 조준 지점까지의 방향
    {
        Vector3 spawnPos = magicSpawnPoint.position;
        Vector3 aimPoint = GetAimPoint();

        Vector3 direction = aimPoint - spawnPos;
        
        if (direction.magnitude < singleMagicMinAimDistance)// 1. 너무 가까운 적 무시
        {
            return aimCamera.transform.forward.normalized;
        }
        
        Vector3 playerForward = playerTransform.forward;// 2. 플레이어 뒤 적 무시
        playerForward.y = 0f;
        playerForward.Normalize();

        Vector3 toTarget = aimPoint - playerTransform.position;
        toTarget.y = 0f;

        if (toTarget.sqrMagnitude > 0.01f)
        {
            float dot = Vector3.Dot(
                playerForward,
                toTarget.normalized);

            if (dot < singleMagicCorrection)
            {
                return aimCamera.transform.forward.normalized;
            }
        }
        
        return direction.normalized;// 3. 정상적인 경우만 AimPoint 사용
    }
    public Vector3 GetPiercingMagicDirection()// 관통 마법 발사 방향 계산 함수 - 마법 발사 위치에서 조준 지점까지의 방향이 너무 짧거나, 카메라 정면과의 각도가 너무 크면 카메라 정면 방향으로 발사
    {
        return aimCamera.transform.forward.normalized;
    }
    public bool TryGetPointMagicPosition(out Vector3 point) // 지점 마법 사용시 마법이 발사될 위치를 반환하는 함수
    {
        point = Vector3.zero;

        if (aimCamera == null) return false;
        if (player == null) return false;

        Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        Vector3 targetPoint;

        // 1. 크로스헤어 Raycast 성공
        if (Physics.Raycast(ray, out RaycastHit hit, aimDistance, aimLayerMask))
        {
            targetPoint = hit.point;
        }
        // 2. 크로스헤어가 하늘을 봐서 아무것도 안 맞음
        else
        {
            Vector3 forward = aimCamera.transform.forward;
            forward.y = 0f;

            if (forward == Vector3.zero) return false;

            forward.Normalize();

            targetPoint = player.position + forward * maxPointMagicDistance;
        }

        // 3. 플레이어 기준 최대 거리 제한
        Vector3 playerToPoint = targetPoint - player.position;
        playerToPoint.y = 0f;

        if (playerToPoint.magnitude > maxPointMagicDistance)
        {
            targetPoint = player.position + playerToPoint.normalized * maxPointMagicDistance;
        }

        // 4. targetPoint에서 아래로 쏴서 바닥 위치 찾기
        Vector3 downRayStart = targetPoint + Vector3.up * groundCheckHeight;

        if (Physics.Raycast( downRayStart, Vector3.down, out RaycastHit groundHit, groundCheckDistance, groundLayerMask))
        {
            point = groundHit.point + Vector3.up * pointMagicOffsetY;
            return true;
        }

        return false;
    }
}