using System;
using FlappyBird.Manager;
using UnityEngine;

namespace FlappyBird.Player
{
    public class PlayerMovement : MonoBehaviour
    {
        private static readonly int IsMovingHash = Animator.StringToHash("isMoving");

        [Header("References")]
        [SerializeField] private Rigidbody2D playerRigidbody;
        [SerializeField] private Animator playerAnimator;

        private PlayerProperties playerProperties;

        public void Initialize(PlayerProperties playerProperties)
        {
            this.playerProperties = playerProperties;

            EventManager.Instance.OnTap += Jump;
        }

        private void OnDisable()
        {
            EventManager.Instance.OnTap -= Jump;
        }

        private void FixedUpdate()
        {
            if (ShouldMove())
            {
                Move();
                UpdatePlayerRotation();
            }
        }

        private bool ShouldMove()
        {
            return GameManager.Instance != null && GameManager.Instance.IsGameStarted && !GameManager.Instance.IsGameOver;
        }

        private void Move()
        {
            playerRigidbody.linearVelocity = new Vector2(playerProperties.MoveSpeed, playerRigidbody.linearVelocity.y);
        }

        private void Jump()
        {
            if (!GameManager.Instance.IsGameStarted)
            {
                GameManager.Instance.StartGame();
            }

            if (!GameManager.Instance.IsGameOver)
            {
                playerRigidbody.linearVelocity = new Vector2(playerRigidbody.linearVelocity.x, playerProperties.JumpForce);
                SoundManager.Instance.PlaySound(SoundManager.SoundType.Jump);
            }
        }

        private void UpdatePlayerRotation()
        {
            var t = Mathf.InverseLerp(playerProperties.MoveSpeed, -10f, playerRigidbody.linearVelocity.y);
            var targetRotation = Mathf.Lerp(30f, -90f, t);
            transform.rotation = Quaternion.Euler(0f, 0f, targetRotation);
        }

        public void StartPlayerAnimation()
        {
            SetAnimationState(true);
        }

        public void StopPlayerAnimation()
        {
            SetAnimationState(false);
        }

        private void SetAnimationState(bool isMoving)
        {
            if (playerAnimator != null)
            {
                playerAnimator.SetBool(IsMovingHash, isMoving);
            }
        }

        public void StopPlayerMovement()
        {
            if (playerRigidbody != null)
            {
                playerRigidbody.linearVelocity = Vector2.zero;
            }
        }

        public void EnableGravity()
        {
            if (playerRigidbody != null)
            {
                playerRigidbody.gravityScale = playerProperties.GravityScale;
            }
        }
    }
}