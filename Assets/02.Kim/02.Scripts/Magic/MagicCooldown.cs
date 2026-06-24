using UnityEngine;
using System.Collections;

public class MagicCooldown : MonoBehaviour
{
    [Header("마법 쿨다운 이미지")]
    [SerializeField] private MagicCooldownUI singleMagicCooldownUI;
    [SerializeField] private MagicCooldownUI piercingMagicCooldownUI;
    [SerializeField] private MagicCooldownUI pointMagicCooldownUI;
    [SerializeField] private MagicCooldownUI blinkCooldownUI;

    public bool CanUseSingleMagic { get; private set; } = true;
    public bool CanUsePiercingMagic { get; private set; } = true;
    public bool CanUsePointMagic { get; private set; } = true;
    public bool CanUseBlink { get; private set; } = true;

    private float singleCooldownTimer;
    private float singleCooldownDuration;

    private float piercingCooldownTimer;
    private float piercingCooldownDuration;

    private float pointCooldownTimer;
    private float pointCooldownDuration;


    private float blinkCooldownTimer;
    private float blinkCooldownDuration;

    private void Update()
    {
        UpdateCooldownUI();
    }
    public void StartSingleCooldown(float cooldown) // 단일 마법 쿨다운 시작
    {
        singleCooldownDuration = cooldown;
        singleCooldownTimer = cooldown;

        StartCoroutine(SingleCooldownCoroutine(cooldown));
    }
    public void StartPiercingCooldown(float cooldown) // 관통 마법 쿨다운 시작
    {
        piercingCooldownDuration = cooldown;
        piercingCooldownTimer = cooldown;

        StartCoroutine(PiercingCooldownCoroutine(cooldown));
    }
    public void StartPointCooldown(float cooldown) // 지점 마법 쿨다운 시작
    {
        pointCooldownDuration = cooldown;
        pointCooldownTimer = cooldown;

        StartCoroutine(PointCooldownCoroutine(cooldown));
    }
    public void StartBlinkCooldown(float cooldown) // 블링크 쿨다운 시작
    {
        blinkCooldownDuration = cooldown;
        blinkCooldownTimer = cooldown;

        StartCoroutine(BlinkCooldownCoroutine(cooldown));
    }
    private IEnumerator SingleCooldownCoroutine(float cooldown) // 단일 마법 쿨다운
    {
        CanUseSingleMagic = false;
        yield return new WaitForSeconds(cooldown);
        CanUseSingleMagic = true;
    }
    private IEnumerator PiercingCooldownCoroutine(float cooldown) // 관통 마법 쿨다운
    {
        CanUsePiercingMagic = false;
        //Debug.Log("관통 마법 사용");
        yield return new WaitForSeconds(cooldown);
        CanUsePiercingMagic = true;
        //Debug.Log("관통 마법 쿨다운 완료");
    }
    private IEnumerator PointCooldownCoroutine(float cooldown) // 지점 마법 쿨다운
    {
        CanUsePointMagic = false;
        //Debug.Log("지점 마법 사용");
        yield return new WaitForSeconds(cooldown);
        CanUsePointMagic = true;
        //Debug.Log("지점 마법 쿨다운 완료");
    }
    private IEnumerator BlinkCooldownCoroutine(float cooldown) // 블링크 쿨다운
    {
        CanUseBlink = false;
        //Debug.Log("블링크 사용");
        yield return new WaitForSeconds(cooldown);
        CanUseBlink = true;
        //Debug.Log("블링크 쿨다운 완료");
    }
    private void UpdateCooldownUI() // 마법 쿨다운 UI 업데이트
    {
        if (!CanUseSingleMagic)
        {
            singleCooldownTimer -= Time.deltaTime;
        }

        if (!CanUsePiercingMagic)
        {
            piercingCooldownTimer -= Time.deltaTime;
        }

        if (!CanUsePointMagic)
        {
            pointCooldownTimer -= Time.deltaTime;
        }

        if (!CanUseBlink)
        {
            blinkCooldownTimer -= Time.deltaTime;
        }

        singleCooldownTimer = Mathf.Max(singleCooldownTimer, 0f);
        piercingCooldownTimer = Mathf.Max(piercingCooldownTimer, 0f);
        pointCooldownTimer = Mathf.Max(pointCooldownTimer, 0f);
        blinkCooldownTimer = Mathf.Max(blinkCooldownTimer, 0f);

        if (singleMagicCooldownUI != null)
            singleMagicCooldownUI.SetCooldown(singleCooldownTimer, singleCooldownDuration);

        if (piercingMagicCooldownUI != null)
            piercingMagicCooldownUI.SetCooldown(piercingCooldownTimer, piercingCooldownDuration);

        if (pointMagicCooldownUI != null)
            pointMagicCooldownUI.SetCooldown(pointCooldownTimer, pointCooldownDuration);

        if (blinkCooldownUI != null)
            blinkCooldownUI.SetCooldown(blinkCooldownTimer, blinkCooldownDuration);
    }
}
