using System.Collections;
using FlappyBird.Manager;
using UnityEngine;
using Random = UnityEngine.Random;

namespace FlappyBird
{
    public class ObstacleSpawner : MonoBehaviour
    {
        [SerializeField] private Transform obstaclePrefab;

        [Header("Spawn Settings")]
        [SerializeField] private float minHeightBetweenObstacles;
        [SerializeField] private float minWidthBetweenObstacles;
        [SerializeField] private float maxHeightDifference; // to not get huge jumps between obstacles
        [SerializeField] private float spawnInterval;
        [SerializeField] private int initialObstacleCount = 10;

        private float minHeightOppositeObstacleSpawnPoint;
        private float minHeightSpawnPoint;
        private float maxHeightSpawnPoint;
        private Vector2 lastObstaclePosition = Vector2.zero;

        public void Initialize()
        {
            CalculateSpawnBounds();
        }

        private void CalculateSpawnBounds()
        {
            var obstacleBodyModel = obstaclePrefab.GetChild(1).GetChild(0).GetComponent<SpriteRenderer>();
            var obstacleBoundSizeY = obstacleBodyModel.bounds.size.y; // to find opposite obstacle height point, we need it sprite bound size

            minHeightSpawnPoint = obstacleBoundSizeY * 4 / 5 * -1;
            maxHeightSpawnPoint = obstacleBoundSizeY * 2 / 5 * -1;
            minHeightOppositeObstacleSpawnPoint = obstacleBoundSizeY + minHeightBetweenObstacles;
        }

        private void OnDestroy()
        {
            StopAllCoroutines();
        }

        public void InitializeObstacles()
        {
            for (int i = 0; i < initialObstacleCount; i++)
            {
                SpawnObstaclePair();
            }

            StartSpawning();
        }

        private void StartSpawning()
        {
            StartCoroutine(SpawnObstacleRoutine());
        }

        private void SpawnObstaclePair()
        {
            var obstacle = ObjectPoolManager.Instance.GetObstacle();
            obstacle.transform.position = GetNextObstaclePosition();
            obstacle.CanScore = true;

            var oppositeObstacle = ObjectPoolManager.Instance.GetObstacle();
            oppositeObstacle.transform.position = GetOppositeObstaclePosition();
            FlipObstacleVertically(oppositeObstacle);
        }

        private IEnumerator SpawnObstacleRoutine()
        {
            var t = 0f;

            while (!GameManager.Instance.IsGameOver)
            {
                SpawnObstaclePair();

                while (t < spawnInterval)
                {
                    t += Time.deltaTime;
                    yield return null;
                }

                t = 0f;
            }
        }

        public void StopSpawnObstacle()
        {
            StopCoroutine(SpawnObstacleRoutine());
        }

        private Vector2 GetNextObstaclePosition()
        {
            if (lastObstaclePosition == Vector2.zero)
            {
                var playerPosition = PlayerManager.Instance.GetPlayerPosition();
                var firstY = Random.Range(minHeightSpawnPoint, maxHeightSpawnPoint);
                lastObstaclePosition = new Vector2(playerPosition.x + 12f, firstY); // this will change at start of level
                return lastObstaclePosition;
            }

            return GetRandomObstaclePosition();
        }

        private Vector2 GetRandomObstaclePosition()
        {
            var minAllowedY = Mathf.Max(minHeightSpawnPoint, lastObstaclePosition.y - maxHeightDifference);
            var maxAllowedY = Mathf.Min(maxHeightSpawnPoint, lastObstaclePosition.y + maxHeightDifference);

            var newX = lastObstaclePosition.x + minWidthBetweenObstacles;
            var clampedY = Random.Range(minAllowedY, maxAllowedY);

            lastObstaclePosition = new Vector2(newX, clampedY);

            return lastObstaclePosition;
        }

        private Vector2 GetOppositeObstaclePosition()
        {
            var newY = lastObstaclePosition.y + minHeightOppositeObstacleSpawnPoint;
            return new Vector2(lastObstaclePosition.x, newY);
        }

        private void FlipObstacleVertically(Obstacle obstacle)
        {
            var newY = obstacle.transform.localScale.y * -1;
            obstacle.transform.localScale = new Vector2(obstacle.transform.localScale.x, newY);
        }
    }
}