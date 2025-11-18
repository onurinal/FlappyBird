using FlappyBird.Manager;
using UnityEngine;

namespace FlappyBird
{
    public class GroundDeath : MonoBehaviour
    {
        private void OnCollisionEnter2D(Collision2D other)
        {
            var player = other.gameObject.GetComponentInParent<PlayerManager>();
            if (player != null)
            {
                GameManager.Instance.GameOver();
            }
        }
    }
}