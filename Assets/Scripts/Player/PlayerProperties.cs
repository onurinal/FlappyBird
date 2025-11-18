using UnityEngine;

namespace FlappyBird.Player
{
    [CreateAssetMenu(fileName = "PlayerProperties", menuName = "FlappyBird/Player Properties")]
    public class PlayerProperties : ScriptableObject
    {
        [SerializeField] private float moveSpeed;
        [SerializeField] private float jumpForce;
        [SerializeField] private float gravityScale;

        public float MoveSpeed => moveSpeed;
        public float JumpForce => jumpForce;
        public float GravityScale => gravityScale;
    }
}