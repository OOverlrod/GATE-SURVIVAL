using DeaYunKim;
using UnityEngine;

public class MagicSelectedUI : MonoBehaviour
{
    [SerializeField] private GameObject piercingSlotStress;
    [SerializeField] private GameObject pointSlotStress;
    private void Start()
    {
        UpdateSelectedUI(SelectedMagic.Single);
    }
    public void UpdateSelectedUI(SelectedMagic selectedMagic)
    {
        if (piercingSlotStress != null)
            piercingSlotStress.SetActive(false);

        if (pointSlotStress != null)
            pointSlotStress.SetActive(false);

        switch (selectedMagic)
        {
            case SelectedMagic.Piercing:
                if (piercingSlotStress != null)
                    piercingSlotStress.SetActive(true);
                break;

            case SelectedMagic.Point:
                if (pointSlotStress != null)
                    pointSlotStress.SetActive(true);
                break;

            case SelectedMagic.Single:
                break;
        }
    }
}