using UnityEngine;
using StarterAssets;

public class BlinkSkill : MonoBehaviour
{
    [Header("블링크 설정")]
    [SerializeField] private float blinkDistance = 5f;
    [SerializeField] private float cooldown = 3f;

    [Header("충돌 체크")]
    [SerializeField] private LayerMask obstacleLayerMask;
    [SerializeField] private float wallCheckHeight = 1f;
    [SerializeField] private float wallOffset = 0.5f;

    [Header("참조")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private MagicCooldown magicCooldown;

    private StarterAssetsInputs inputs;

    private void Awake()
    {
        inputs = GetComponent<StarterAssetsInputs>();

        if (characterController == null)
            characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (InGameUIManager.Instance != null && InGameUIManager.Instance.IsEscOpen)
        {
            inputs.blink = false;
            return;
        }

        if (inputs.blink)
        {
            inputs.blink = false;
            TryBlink();
        }
    }

    private void TryBlink()
    {
        if (InGameUIManager.Instance != null && InGameUIManager.Instance.IsEscOpen)
        {
            return;
        }

        if (magicCooldown != null && !magicCooldown.CanUseBlink) return;

        Vector3 direction = GetBlinkDirection();

        if (direction.sqrMagnitude < 0.01f) return;

        Vector3 startPos = transform.position;
        Vector3 targetPos = startPos + direction * blinkDistance;

        Vector3 rayStart = startPos + Vector3.up * wallCheckHeight;

        if (Physics.Raycast(rayStart, direction, out RaycastHit hit, blinkDistance, obstacleLayerMask))
        {
            targetPos = hit.point - direction * wallOffset;
        }

        characterController.enabled = false;
        transform.position = targetPos;
        characterController.enabled = true;

        SoundManager.Instance?.PlaySFX("Blink", targetPos);

        if (magicCooldown != null)
            magicCooldown.StartBlinkCooldown(cooldown);
    }

    private Vector3 GetBlinkDirection()
    {
        Vector2 moveInput = inputs.move;

        if (moveInput.sqrMagnitude > 0.01f)
        {
            Vector3 cameraForward = cameraTransform.forward;
            Vector3 cameraRight = cameraTransform.right;

            cameraForward.y = 0f;
            cameraRight.y = 0f;

            cameraForward.Normalize();
            cameraRight.Normalize();

            Vector3 direction = cameraForward * moveInput.y + cameraRight * moveInput.x;
            direction.Normalize();

            return direction;
        }

        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        return forward;
    }
}