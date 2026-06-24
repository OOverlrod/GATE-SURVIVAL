using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Seokmin;

public class RayCastCenter : MonoBehaviour
{
    public Camera mainCamera;
    public float distance = 20f;
    public float pickupDistance = 3f;
    public LayerMask itemLayerMask;

    private IUsableItem currentItem;
    private Transform currentItemTransform;

    private IInteractable currentInteractable;
    private Transform currentInteractableTransform;

    [Header("참조")]
    [SerializeField] public Transform player;

    [Header("UI")]
    [SerializeField] public GameObject itemInfoPanel;
    [SerializeField] public TMP_Text itemNameText;
    [SerializeField] public TMP_Text itemDescriptionText;
    [SerializeField] public TMP_Text itemActionText;

    [Header("아이템 설명 UI 크기")]
    [SerializeField] private RectTransform itemInfoPanelRect;
    [SerializeField] private RectTransform descriptionTextRect;
    [SerializeField] private float panelWidth = 420f;
    [SerializeField] private float minPanelHeight = 140f;
    [SerializeField] private float descriptionPadding = 80f;

    private Vector3 currentHitPoint;

    private void Awake()
    {
        ConnectionCheck();
    }

    private void Update()
    {
        RayCast();

        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            Use();
        }
    }

    private void RayCast()
    {
        if (mainCamera == null) return;

        Ray ray = new Ray
            (mainCamera.transform.position, mainCamera.transform.forward);

        Debug.DrawRay(ray.origin, ray.direction * distance, Color.red);

        if (Physics.Raycast(ray, out RaycastHit hit, distance, itemLayerMask))
        {
            //Debug.Log($"Raycast Hit : {hit.collider.name}");
            IUsableItem item = hit.collider.GetComponentInParent<IUsableItem>();

            if (item != null)
            {
                currentItem = item;
                currentItemTransform = hit.collider.transform;
                currentHitPoint = hit.point;

                currentInteractable = null;
                currentInteractableTransform = null;

                ShowItemInfo(item);
                return;
            }

            //Debug.Log("맞긴 했는데 IUsableItem 없음");
            IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();

            if (interactable != null)
            {
                currentInteractable = interactable;
                currentInteractableTransform = hit.collider.transform;
                currentHitPoint = hit.point;

                currentItem = null;
                currentItemTransform = null;

                ShowInteractableInfo();
                return;
            }
        }
        HideItemInfo();
    }

    private void ShowItemInfo(IUsableItem item)
    {
        if (currentItem == null) return;
        if (currentItemTransform == null) return;

        itemInfoPanel.SetActive(true);

        itemNameText.text = item.ItemName;
        itemDescriptionText.text = item.Description;

        float playerToItemDistance = Vector3.Distance(player.position, currentHitPoint);

        if (playerToItemDistance > pickupDistance)
        {
            itemActionText.text = "너무 멀리 있습니다.";
        }
        else
        {
            itemActionText.text = "[F] 사용";
        }

        UpdateItemInfoPanelSize();
    }
    private void ShowInteractableInfo()
    {
        if (currentInteractable == null) return;
        if (currentInteractableTransform == null) return;

        itemInfoPanel.SetActive(true);

        if (currentInteractable is NPCSpawnManager)
        {
            itemNameText.text = "타워 활성화";
            itemDescriptionText.text = "50 골드를 사용하여 비활성화된 타워를 활성화 시킬 수 있다";
        }
        else if (currentInteractable is BaseHealth)
        {
            itemNameText.text = "본진 수리";
            itemDescriptionText.text = "100 골드를 사용하여 본진 체력 200 회복할 수 있다";
        }

        float playerToObjectDistance = Vector3.Distance(player.position, currentHitPoint);

        if (playerToObjectDistance > pickupDistance)
        {
            itemActionText.text = "너무 멀리 있습니다.";
        }
        else
        {
            itemActionText.text = "[F] 사용";
        }

        UpdateItemInfoPanelSize();
    }

    private void HideItemInfo()
    {
        if (itemInfoPanel != null)
        {
            itemInfoPanel.SetActive(false);
        }
        currentItem = null;
        currentItemTransform = null;

        currentInteractable = null;
        currentInteractableTransform = null;
    }

    private void Use()
    {
        if (player == null) return;
        // 1. 아이템 상호작용
        if (currentItem != null && currentItemTransform != null)
        {
            float playerToItemDistance =
                Vector3.Distance(player.position, currentHitPoint);

            if (playerToItemDistance > pickupDistance)
            {
                //Debug.Log("아이템이 너무 멀리 있습니다.");
                return;
            }

            currentItem.Use(player.gameObject, currentItemTransform.gameObject);

            HideItemInfo();
            return;
        }
        // 2. NPC / 오브젝트 상호작용
        if (currentInteractable != null && currentInteractableTransform != null)
        {
            float playerToObjectDistance =
                Vector3.Distance(player.position, currentHitPoint);

            if (playerToObjectDistance > pickupDistance)
            {
                //Debug.Log("상호작용 대상이 너무 멀리 있습니다.");
                return;
            }

            //Debug.Log($"상호작용 대상: {currentInteractable.GetType().Name}");
            //Debug.Log($"상호작용 Transform: {currentInteractableTransform.name}");
            //Debug.Log($"전달한 Player 오브젝트: {player.gameObject.name}, Tag: {player.gameObject.tag}");

            currentInteractable.Interact(player.gameObject);

            //Debug.Log("상호작용 실행");
            HideItemInfo();
            return;
        }
    }
    private void UpdateItemInfoPanelSize() //아이템 설명 UI 크기 업데이트
    {
        if (itemInfoPanelRect == null) return;
        if (descriptionTextRect == null) return;
        if (itemDescriptionText == null) return;

        descriptionTextRect.sizeDelta = new Vector2(
            panelWidth - 40f,
            descriptionTextRect.sizeDelta.y
        );

        itemDescriptionText.ForceMeshUpdate();

        float descriptionHeight = itemDescriptionText.preferredHeight;

        float targetHeight = Mathf.Max(
            minPanelHeight,
            descriptionHeight + descriptionPadding
        );

        itemInfoPanelRect.sizeDelta = new Vector2(panelWidth, targetHeight);
    }
    private void ConnectionCheck()//연결 채크 함수
    {
        if (mainCamera == null)
        {
            Debug.LogError("Main Camera가 연결되지 않았습니다.");
        }
        if (player == null)
        {
            Debug.LogError("Player가 연결되지 않았습니다.");
        }
        if (itemNameText == null)
        {
            Debug.LogError("Item Name Text가 연결되지 않았습니다.");
        }
        if (itemDescriptionText == null)
        {
            Debug.LogError("Item Description Text가 연결되지 않았습니다.");
        }
        if (itemActionText == null)
        {
            Debug.LogError("Item Action Text가 연결되지 않았습니다.");
        }
        if (itemInfoPanel == null)
        {
            Debug.LogError("Item Info Panel이 연결되지 않았습니다.");
        }
    }
}