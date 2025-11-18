using FlappyBird.Player;
using UnityEngine;

namespace FlappyBird.Manager
{
    public class PlayerManager : MonoBehaviour
    {
        public static PlayerManager Instance { get; private set; }

        [Header("Player Components")]
        [SerializeField] private PlayerProperties playerProperties;
        [SerializeField] private PlayerMovement playerMovement;

        private void Awake()
        {
            InitializeSingleton();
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

        public void Initialize()
        {
            playerMovement.Initialize(playerProperties);

            playerMovement.StartPlayerAnimation();
        }

        public void OnGameStart()
        {
            playerMovement.EnableGravity();
        }

        public void OnGameEnd()
        {
            playerMovement.StopPlayerAnimation();
            playerMovement.StopPlayerMovement();
        }

        public Vector2 GetPlayerPosition() => transform.position;
    }
}