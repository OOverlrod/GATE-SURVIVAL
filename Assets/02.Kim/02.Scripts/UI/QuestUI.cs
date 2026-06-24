using Seokmin;
using TMPro;
using UnityEngine;

public class QuestUI : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private QuestData questData;

    [Header("UI")]
    [SerializeField] private TMP_Text questName;
    [SerializeField] private TMP_Text questDetails;
    [SerializeField] private TMP_Text questDiscount;

    [Header("패널 크기 조절")]
    [SerializeField] private RectTransform questPanel;
    [SerializeField] private float minPanelHeight = 120f;
    [SerializeField] private float paddingHeight = 70f;

    private void Update()
    {
        if (questData == null) return;
        if (questName == null) return;
        if (questDetails == null) return;

        if (questData.IsCompleted)
        {
            questName.text = "Quest";
            questDetails.text = "Complete";
            questDiscount.text = "Discount";
            return;
        }

        QuestStageData currentStage = questData.CurrentStage;

        if (currentStage == null)
        {
            questName.text = "Quest";
            questDetails.text = "None";
            questDiscount.text = "Discount";
            return;
        }

        questName.text = "Current Quest";
        questDetails.text = currentStage.stageDescription;
        questDiscount.text = $"({currentStage.CurrentCount}/{currentStage.targetCount})";

        UpdatePanelSize();
    }

    private void UpdatePanelSize()
    {
        if (questPanel == null) return;
        if (questName == null) return;
        if (questDetails == null) return;
        if (questDiscount == null) return;

        questName.ForceMeshUpdate();
        questDetails.ForceMeshUpdate();
        questDiscount.ForceMeshUpdate();

        float targetHeight =
            questName.preferredHeight +
            questDetails.preferredHeight +
            questDiscount.preferredHeight +
            paddingHeight;

        targetHeight = Mathf.Max(minPanelHeight, targetHeight);

        questPanel.sizeDelta = new Vector2
            ( questPanel.sizeDelta.x, targetHeight );
    }
}
