using UnityEngine;
using UnityEngine.InputSystem;

public class LobbyUIManager : MonoBehaviour
{
    [SerializeField] private GameObject settingPanel;

    private void Start()
    {
        if (settingPanel != null)
        {
            settingPanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ToggleSettingPanel();
        }
    }

    public void ToggleSettingPanel()
    {
        if (settingPanel == null) return;

        settingPanel.SetActive(!settingPanel.activeSelf);
    }

    public void OpenSettingPanel()
    {
        if (settingPanel != null)
        {
            settingPanel.SetActive(true);
        }
    }

    public void CloseSettingPanel()
    {
        if (settingPanel != null)
        {
            settingPanel.SetActive(false);
        }
    }
}