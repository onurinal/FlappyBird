using UnityEngine;

namespace FlappyBird.Manager
{
    public class ObjectPoolManager : MonoBehaviour
    {
        public static ObjectPoolManager Instance { get; private set; }

        [Header("Obstacle Pool Settings")]
        [SerializeField] private Obstacle obstaclePrefab;
        [SerializeField] private Transform obstacleParent;
        [SerializeField] private int obstaclePoolSize = 10;

        private PoolableObject<Obstacle> obstaclePool;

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
            if (obstaclePool != null)
            {
                Debug.LogWarning("ObjectPoolManager is already initialized");
                return;
            }

            CreateObstaclePool();
        }

        private void CreateObstaclePool()
        {
            obstaclePool = new PoolableObject<Obstacle>(obstaclePrefab, obstacleParent, obstaclePoolSize);
            obstaclePool.Initialize();
        }

        public Obstacle GetObstacle()
        {
            if (obstaclePool == null)
            {
                Debug.LogError("obstaclePool is not initialized. Call Initialize() first!");
                return null;
            }

            return obstaclePool.GetObject();
        }

        public void ReturnObstacle(Obstacle obstacle)
        {
            if (obstaclePool == null)
            {
                Debug.LogError("obstaclePool is not initialized. Call Initialize() first!");
                return;
            }

            if (obstacle == null)
            {
                Debug.LogWarning("obstacle is null");
                return;
            }

            obstaclePool.ReturnObject(obstacle);
        }
    }
}