using FlappyBird.Manager;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FlappyBird.Player
{
    public class PlayerInputHandler : MonoBehaviour
    {
        private PlayerInputActions playerInputActions;

        private void OnEnable()
        {
            if (playerInputActions == null)
            {
                playerInputActions = new PlayerInputActions();
            }

            playerInputActions.Player.Enable();
            playerInputActions.Player.Tap.performed += HandleTap;
        }

        private void OnDisable()
        {
            if (playerInputActions != null)
            {
                playerInputActions.Player.Disable();
                playerInputActions.Player.Tap.performed -= HandleTap;
            }
        }

        private void HandleTap(InputAction.CallbackContext context)
        {
            EventManager.Instance.HandleTap();
        }
    }
}