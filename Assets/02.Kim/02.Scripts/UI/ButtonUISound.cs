using Seokmin;
using UnityEngine;

public class UIButtonSound : MonoBehaviour
{
    public void PlayButtonSound()
    {
        SoundManager.Instance.PlaySFX("Button", Camera.main.transform.position);
    }
    public void QuitGame()
    {
        StageSceneManager.Instance.QuitGame();
    }
}