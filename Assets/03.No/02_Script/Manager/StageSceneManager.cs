using UnityEngine;
using UnityEngine.SceneManagement;

namespace Seokmin
{
    public class StageSceneManager : MonoBehaviour
    {
        public static StageSceneManager Instance { get; private set; }

        [SerializeField] private PlayerData playerData;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            playerData.Init();

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        
        public void LoadLobbyScene() 
        {
            Time.timeScale = 1f;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            SceneManager.LoadScene("Lobby"); 
        }
        public void LoadReadyScene()
        {
            Time.timeScale = 1f;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            SceneManager.LoadScene("Ready");
        }

        public void LoadMainScene() 
        {
            playerData.Init();

            SceneManager.LoadScene("Main"); 
        }

        public void LoadVictoryScene() 
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            SceneManager.LoadScene("Victory");
        }

        public void LoadDefeatScene() 
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            SceneManager.LoadScene("Defeat"); 
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
        }
    }
}