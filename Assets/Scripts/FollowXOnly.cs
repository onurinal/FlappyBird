using UnityEngine;

namespace FlappyBird
{
    public class FollowXOnly : MonoBehaviour
    {
        [SerializeField] private Transform target;

        private Vector2 offset;

        private void Start()
        {
            offset = transform.position - target.position;
        }

        private void LateUpdate()
        {
            transform.position = new Vector3(target.position.x + offset.x, transform.position.y, transform.position.z);
        }
    }
}