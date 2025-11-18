using System;
using UnityEngine;

namespace FlappyBird.Manager
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance { get; private set; }

        [SerializeField] private AudioSource audioSource;

        [Header("Audio Clips")]
        [SerializeField] private AudioClip hitSound;
        [SerializeField] private AudioClip jumpSound;
        [SerializeField] private AudioClip dieSound;
        [SerializeField] private AudioClip passSound;
        [SerializeField] private AudioClip pointSound;

        public enum SoundType
        {
            Hit,
            Jump,
            Die,
            Pass,
            Point
        }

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

        public void PlaySound(SoundType soundType)
        {
            switch (soundType)
            {
                case SoundType.Hit:
                    audioSource.PlayOneShot(hitSound);
                    break;
                case SoundType.Jump:
                    audioSource.PlayOneShot(jumpSound);
                    break;
                case SoundType.Die:
                    audioSource.PlayOneShot(dieSound);
                    break;
                case SoundType.Pass:
                    audioSource.PlayOneShot(passSound);
                    break;
                case SoundType.Point:
                    audioSource.PlayOneShot(pointSound);
                    break;
                default:
                    audioSource.PlayOneShot(passSound);
                    break;
            }
        }
    }
}