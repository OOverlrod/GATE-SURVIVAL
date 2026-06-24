using DeaYunKim;
using UnityEngine;
using UnityEngine.InputSystem;

public class MagicSelector : MonoBehaviour
{
    [Header("마법 선택UI")]
    [SerializeField] private MagicSelectedUI magicSelectedUI;
    public SelectedMagic selectedMagic { get; private set; } = SelectedMagic.Single;

    private void Start()
    {
        if (magicSelectedUI != null)
        {
            magicSelectedUI.UpdateSelectedUI(selectedMagic);
        }
    }

    public void HandleSelectInput(MagicCooldown magicCooldown)
    {
        if (InGameUIManager.Instance != null && InGameUIManager.Instance.IsEscOpen)
        {
            return;
        }

        if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame) // Q키로 마법 선택 및 취소
        {
            if (selectedMagic == SelectedMagic.Piercing)
            {
                CancelSelection();
                return;
            }

            if (!magicCooldown.CanUsePiercingMagic)
            {
                return;
            }

            selectedMagic = SelectedMagic.Piercing;

            if (magicSelectedUI != null)
            {
                magicSelectedUI.UpdateSelectedUI(selectedMagic);
            }
        }

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) // E키로 마법 선택 및 취소
        {
            if (selectedMagic == SelectedMagic.Point)
            {
                CancelSelection();
                return;
            }

            if (!magicCooldown.CanUsePointMagic)
            {
                return;
            }

            selectedMagic = SelectedMagic.Point;

            if (magicSelectedUI != null)
            {
                magicSelectedUI.UpdateSelectedUI(selectedMagic);
            }
        }
    }
    public void CancelSelection()
    {
        selectedMagic = SelectedMagic.Single;

        if (magicSelectedUI != null)
        {
            magicSelectedUI.UpdateSelectedUI(selectedMagic);
        }
        //Debug.Log("마법 취소");
    }
}
