using UnityEngine;
using UnityEngine.UI;

namespace Seokmin
{
    public class SceneChangeButton : MonoBehaviour
    {
        public enum TargetScene
        {
            Lobby,
            Ready,
            Main,
            Victory,
            Defeat
        }

        [Header("이동할 목표 씬 선택")]
        [SerializeField] private TargetScene targetScene;

        void Start()
        {
            Button btn = GetComponent<Button>();

            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();

                btn.onClick.AddListener(() => {
                    if (StageSceneManager.Instance != null)
                    {
                        switch (targetScene)
                        {
                            case TargetScene.Lobby:
                                StageSceneManager.Instance.LoadLobbyScene();
                                break;
                            case TargetScene.Ready:
                                StageSceneManager.Instance.LoadReadyScene();
                                break;
                            case TargetScene.Main:
                                StageSceneManager.Instance.LoadMainScene();
                                break;
                            case TargetScene.Victory:
                                StageSceneManager.Instance.LoadVictoryScene();
                                break;
                            case TargetScene.Defeat:
                                StageSceneManager.Instance.LoadDefeatScene();
                                break;
                        }
                    }
                });
            }
        }
    }
}