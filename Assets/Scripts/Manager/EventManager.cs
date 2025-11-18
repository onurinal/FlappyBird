using System;
using UnityEngine;

namespace FlappyBird.Manager
{
    public class EventManager : MonoBehaviour
    {
        public static EventManager Instance;

        public event Action OnTap;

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

        public void HandleTap()
        {
            OnTap?.Invoke();
        }
    }
}