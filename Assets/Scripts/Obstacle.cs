using System.Collections;
using FlappyBird.Manager;
using UnityEngine;

namespace FlappyBird
{
    public class Obstacle : MonoBehaviour
    {
        [SerializeField] private Collider2D passZoneCollider;

        public bool CanScore { get; set; } = false;

        private void OnCollisionEnter2D(Collision2D other)
        {
            var player = other.gameObject.CompareTag("Player");

            if (player)
            {
                GameManager.Instance.GameOver();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.gameObject.CompareTag("Player");

            if (player)
            {
                if (CanScore) // to prevent double point
                {
                    UIManager.Instance.IncreaseScore();
                    SoundManager.Instance.PlaySound(SoundManager.SoundType.Point);
                }

                passZoneCollider.enabled = false;
                CanScore = false;
                StartCoroutine(ReturnToPoolRoutine());
            }
        }

        private IEnumerator ReturnToPoolRoutine()
        {
            yield return new WaitForSeconds(3f);

            if (!GameManager.Instance.IsGameOver)
            {
                ResetObstacle();
                ObjectPoolManager.Instance.ReturnObstacle(this);
            }
        }

        private void ResetObstacle()
        {
            passZoneCollider.enabled = true;
            transform.localScale = Vector3.one;
        }
    }
}