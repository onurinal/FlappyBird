using UnityEngine;

namespace FlappyBird.Manager
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private ObstacleSpawner obstacleSpawner;

        public bool IsGameStarted { get; private set; }
        public bool IsGameOver { get; private set; }

        private void Awake()
        {
            InitializeSingleton();
            Application.targetFrameRate = 60;
        }

        private void InitializeSingleton()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            InitializeGame();
        }

        private void InitializeGame()
        {
            UIManager.Instance.Initialize();
            ObjectPoolManager.Instance.Initialize();
            PlayerManager.Instance.Initialize();
            obstacleSpawner.Initialize();
        }

        public void StartGame()
        {
            if (IsGameStarted) return;

            IsGameStarted = true;
            UIManager.Instance.StartFadeOutTutorialPanelRoutine();
            PlayerManager.Instance.OnGameStart();
            obstacleSpawner.InitializeObstacles();
        }

        public void GameOver()
        {
            if (IsGameOver) return;

            IsGameOver = true;
            SoundManager.Instance.PlaySound(SoundManager.SoundType.Hit);
            PlayerManager.Instance.OnGameEnd();
            obstacleSpawner.StopSpawnObstacle();
            UIManager.Instance.StartFadeInGameOverPanelRoutine();
        }
    }
}