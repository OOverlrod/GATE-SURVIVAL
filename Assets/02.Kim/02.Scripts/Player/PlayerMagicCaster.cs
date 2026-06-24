using DeaYunKim;
using Seokmin;
using System.Collections;
using System.Drawing;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMagicCaster : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private PlayerData playerData;
    [SerializeField] private Animator animator;
    [SerializeField] private MagicCastExecutor magicCastExecutor; // 마법 시전 로직을 담당하는 컴포넌트 참조 // 리팩토링 으로 인해 추가
    [SerializeField] private MagicCooldown magicCooldown; // 마법 쿨다운 관리 컴포넌트 참조 // 리팩토링으로 인해 추가
    [SerializeField] private MagicSelector magicSelector; // 마법 선택 관리 컴포넌트 참조 // 리팩토링으로 인해 추가
    [SerializeField] private MagicAimRaycast magicAimRaycast;
    [SerializeField] private InGameUIManager inGameUIManager;

    [Header("마법 데이터")]
    [SerializeField] private SingleMagicData singleMagicData;
    [SerializeField] private PiercingMagicData piercingMagicData;
    [SerializeField] private PointMagicData pointMagicData;

    private SelectedMagic pendingMagic;
    private bool hasPendingMagic;
    private bool isCasting;

    private bool waitLeftClickRelease;

    private bool hasReservedPointMagic;
    private Vector3 reservedPointMagicPosition;

    public bool HasReservedPointMagic => hasReservedPointMagic;
    public Vector3 ReservedPointMagicPosition => reservedPointMagicPosition;

    private void Awake()
    {
        CheckConnection();
    }
    private void Update()
    {
        magicSelector.HandleSelectInput(magicCooldown); // 마법 선택 입력 처리 // 리팩토링으로 인해 추가

        if (inGameUIManager != null && inGameUIManager.IsEscOpen)
        {
            return;
        }

        if (Mouse.current != null && Mouse.current.leftButton.isPressed) // 왼쪽 클릭으로 마법 시전
        {
            if (!waitLeftClickRelease)
            {
                CastSelectedMagic();
            }
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame) // 왼쪽 클릭이 릴리즈되면 관통/지점 마법 선택 상태 해제
        {
            waitLeftClickRelease = false;
        }
    }
    private void CastSingleMagic() // 단일 마법 시전
    {
        if (!magicCooldown.CanUseSingleMagic) { return; }

        magicCastExecutor.CastSingleMagic(singleMagicData, magicCooldown.StartSingleCooldown);
    }
    private void CastPiercingMagic() // 관통 마법 시전
    {
        if (!magicCooldown.CanUsePiercingMagic)
        {
            //Debug.Log("관통 마법 쿨타임");
            return;
        }

        magicCastExecutor.CastPiercingMagic(piercingMagicData, magicCooldown.StartPiercingCooldown);
    }
    private void CastPointMagic(Vector3 point) // 지점 마법 시전
    {
        if (!magicCooldown.CanUsePointMagic)
        {
            //Debug.Log("지점 마법 쿨타임");
            return;
        }

        magicCastExecutor.CastPointMagicAtPosition
            ( pointMagicData, point, magicCooldown.StartPointCooldown );
    }
    private void CastSelectedMagic() // 현재 선택된 마법 시전
    {
        if (isCasting) return;

        switch (magicSelector.selectedMagic)
        {
            case SelectedMagic.Single:
                if (!magicCooldown.CanUseSingleMagic) return;
                pendingMagic = SelectedMagic.Single;
                break;

            case SelectedMagic.Piercing:
                if (!magicCooldown.CanUsePiercingMagic)
                {
                    //Debug.Log("관통 마법 쿨타임");
                    return;
                }
                pendingMagic = SelectedMagic.Piercing;
                magicSelector.CancelSelection();
                waitLeftClickRelease = true;
                break;

            case SelectedMagic.Point:
                if (!magicCooldown.CanUsePointMagic)
                {
                    //Debug.Log("지점 마법 쿨타임");
                    return;
                }

                if (magicAimRaycast == null ||
                    !magicAimRaycast.TryGetPointMagicPosition(out reservedPointMagicPosition))
                {
                    //Debug.Log("지점 마법 위치를 찾지 못했습니다.");
                    return;
                }

                hasReservedPointMagic = true;
                pendingMagic = SelectedMagic.Point;

                magicSelector.CancelSelection();
                waitLeftClickRelease = true;
                break;
        }

        hasPendingMagic = true;
        isCasting = true;

        RotatePlayerToCameraForward();
        PlayAttackAnimation();
    }
    private void PlayAttackAnimation() // 플레이어 공격 애니메이션 재생
    {
        if (animator == null) return;

        animator.SetBool("IsRun", false);
        animator.SetTrigger("Attack");
    }
    private void RotatePlayerToCameraForward() // 마법 시전시 플레이어가 카메라 방향으로 회전하도록 하는 함수
    {
        if (Camera.main == null) return;

        Vector3 cameraForward = Camera.main.transform.forward;
        cameraForward.y = 0f;

        if (cameraForward.sqrMagnitude < 0.01f) return;

        Quaternion targetRotation = Quaternion.LookRotation(cameraForward);
        transform.rotation = targetRotation;
    }
    public void AnimationEvent_FireMagic() // 플레이어 공격이 나가는 타이밍에 호출되는 애니메이션 이벤트 함수
    {
        if (!hasPendingMagic) return;

        switch (pendingMagic)
        {
            case SelectedMagic.Single:
                CastSingleMagic();
                break;

            case SelectedMagic.Piercing:
                CastPiercingMagic();
                break;

            case SelectedMagic.Point:
                CastReservedPointMagic();
                break;
        }

        hasPendingMagic = false;
    }
    private void CastReservedPointMagic()
    {
        if (!hasReservedPointMagic) return;

        CastPointMagic(reservedPointMagicPosition);

        hasReservedPointMagic = false;
    }
    public void AnimationEvent_EndMagic() // 플레이어 공격 애니메이션이 끝나는 타이밍에 호출되는 애니메이션 이벤트 함수
    {
        isCasting = false;
    }
    private void CheckConnection()
    {
        if (playerData == null)
        {
            Debug.LogError("PlayerData가 연결되지 않았습니다.");
        }

        if (animator == null)
        {
            Debug.LogError("Animator가 연결되지 않았습니다.");
        }

        if (magicCastExecutor == null)
        {
            Debug.LogError("MagicCastExecutor가 연결되지 않았습니다.");
        }

        if (magicCooldown == null)
        {
            Debug.LogError("MagicCooldownManager가 연결되지 않았습니다.");
        }

        if (magicSelector == null)
        {
            Debug.LogError("MagicSelector가 연결되지 않았습니다.");
        }

        if (singleMagicData == null)
        {
            Debug.LogError("SingleMagicData가 연결되지 않았습니다.");
        }

        if (piercingMagicData == null)
        {
            Debug.LogError("PiercingMagicData가 연결되지 않았습니다.");
        }

        if (pointMagicData == null)
        {
            Debug.LogError("PointMagicData가 연결되지 않았습니다.");
        }
    }
}