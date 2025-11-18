using FlappyBird.Manager;
using UnityEngine;

namespace FlappyBird
{
    public class BackgroundScroller : MonoBehaviour
    {
        [SerializeField] private Material backgroundMaterial;
        [SerializeField] private float scrollSpeed;
        private float offsetX = 0;

        private void LateUpdate()
        {
            if (!GameManager.Instance.IsGameOver)
            {
                offsetX += scrollSpeed * Time.deltaTime;
                backgroundMaterial.mainTextureOffset = new Vector2(offsetX, 0);
            }
        }

        private void OnDestroy()
        {
            backgroundMaterial.mainTextureOffset = Vector2.zero;
        }
    }
}