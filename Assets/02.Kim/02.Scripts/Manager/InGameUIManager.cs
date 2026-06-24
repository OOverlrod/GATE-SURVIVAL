using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class InGameUIManager : MonoBehaviour
{
    public static InGameUIManager Instance { get; private set; }

    [Header("패널")]
    [SerializeField] private StarterAssetsInputs starterAssetsInputs;

    [Header("패널")]
    [SerializeField] private GameObject escPanel;
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject settingPanel;


    private bool isEscOpen;

    public bool IsEscOpen => isEscOpen;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Time.timeScale = 1f;

        isEscOpen = false;

        if (menuPanel != null) menuPanel.SetActive(true);
        if (settingPanel != null) settingPanel.SetActive(false);
        if (escPanel != null) escPanel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ToggleEscPanel();
        }
    }
    public void OpenSettingPanel()
    {
        if (menuPanel != null) menuPanel.SetActive(false);
        if (settingPanel != null) settingPanel.SetActive(true);
    }

    public void CloseSettingPanel()
    {
        if (settingPanel != null) settingPanel.SetActive(false);
        if (menuPanel != null) menuPanel.SetActive(true);
    }

    public void ToggleEscPanel()
    {
        isEscOpen = !isEscOpen;

        if (escPanel != null)
        {
            escPanel.SetActive(isEscOpen);
        }

        if (isEscOpen)
        {
            if (menuPanel != null) menuPanel.SetActive(true);
            if (settingPanel != null) settingPanel.SetActive(false);
        }
        else
        {
            if (settingPanel != null) settingPanel.SetActive(false);
        }

        Time.timeScale = isEscOpen ? 0f : 1f;

        if (starterAssetsInputs != null)
        {
            starterAssetsInputs.cursorLocked = !isEscOpen;
            starterAssetsInputs.cursorInputForLook = !isEscOpen;
            starterAssetsInputs.look = Vector2.zero;

            Cursor.lockState = isEscOpen ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = isEscOpen;
        }
    }

    public void CloseEscPanel()
    {
        isEscOpen = false;

        if (escPanel != null) escPanel.SetActive(false);
        if (settingPanel != null) settingPanel.SetActive(false);
        if (menuPanel != null) menuPanel.SetActive(true);

        Time.timeScale = 1f;

        if (starterAssetsInputs != null)
        {
            starterAssetsInputs.cursorLocked = true;
            starterAssetsInputs.cursorInputForLook = true;
            starterAssetsInputs.look = Vector2.zero;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}