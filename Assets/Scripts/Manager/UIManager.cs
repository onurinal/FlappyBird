using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FlappyBird.Manager
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("Score UI")]
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI gameOverScoreText;

        [Header("Tutorial UI")]
        [SerializeField] private Image tutorialUI;

        [Header("Game Over UI")]
        [SerializeField] private Image gameOverText;
        [SerializeField] private Image scorePanel;
        [SerializeField] private Image playAgainButton;
        [SerializeField] private Image quitButton;

        [Header("Animation Settings")]
        [SerializeField] private float gameOverFadeInDuration = 1f;
        [SerializeField] private float gameOverFadeOutDuration = 1f;
        [SerializeField] private float tutorialFadeOutDuration = 1f;
        [SerializeField] private float moveDistance = 100f;

        private int currentScore;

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

        private void OnDestroy()
        {
            StopAllCoroutines();
        }

        public void Initialize()
        {
            ResetScore();
        }

        private void ResetScore()
        {
            currentScore = 0;
            scoreText.text = currentScore.ToString();
        }

        public void IncreaseScore()
        {
            currentScore++;
            scoreText.text = currentScore.ToString();
        }

        private IEnumerator FadeRoutine(Graphic graphic, float targetAlpha, float moveOffset, float duration)
        {
            if (graphic == null)
            {
                Debug.LogError("Graphic is null");
                yield break;
            }

            float t = 0;
            var startAlpha = graphic.color.a;

            var startPosition = graphic.rectTransform.position;
            var targetPosition = startPosition + Vector3.up * moveOffset;

            while (t < duration)
            {
                var newAlpha = Mathf.Lerp(startAlpha, targetAlpha, t / duration);

                var newColor = graphic.color;
                newColor.a = newAlpha;
                graphic.color = newColor;

                if (!Mathf.Approximately(moveOffset, 0))
                {
                    graphic.transform.position = Vector3.Lerp(startPosition, targetPosition, t / duration);
                }

                t += Time.deltaTime;
                yield return null;
            }

            if (targetAlpha <= Mathf.Epsilon)
            {
                graphic.gameObject.SetActive(false);
            }
        }

        public void StartFadeOutTutorialPanelRoutine()
        {
            StartCoroutine(FadeRoutine(tutorialUI, 0f, 0f, tutorialFadeOutDuration));
        }

        private IEnumerator FadeInGameOverPanelRoutine()
        {
            scoreText.text = " - ";
            yield return new WaitForSeconds(0.5f);
            SoundManager.Instance.PlaySound(SoundManager.SoundType.Die);
            yield return new WaitForSeconds(1f);

            var gameOverPanels = new List<Graphic> { gameOverText, scorePanel, gameOverScoreText };

            foreach (var panel in gameOverPanels)
            {
                StartCoroutine(FadeRoutine(panel, 1f, moveDistance, gameOverFadeInDuration));
            }

            gameOverScoreText.text = currentScore.ToString();
            SoundManager.Instance.PlaySound(SoundManager.SoundType.Pass);
            yield return new WaitForSeconds(0.5f);

            var gameOverButtons = new List<Graphic> { playAgainButton, quitButton };
            foreach (var button in gameOverButtons)
            {
                StartCoroutine(FadeRoutine(button, 1f, moveDistance, gameOverFadeInDuration));
            }

            playAgainButton.gameObject.SetActive(true);
            quitButton.gameObject.SetActive(true);
            SoundManager.Instance.PlaySound(SoundManager.SoundType.Pass);
        }

        public void StartFadeInGameOverPanelRoutine()
        {
            StartCoroutine(FadeInGameOverPanelRoutine());
        }

        public IEnumerator FadeOutGameOverPanelRoutine()
        {
            var gameOverElements = new List<Graphic> { gameOverText, scorePanel, gameOverScoreText, playAgainButton, quitButton };
            foreach (var element in gameOverElements)
            {
                StartCoroutine(FadeRoutine(element, 0f, moveDistance, gameOverFadeOutDuration));
            }

            SoundManager.Instance.PlaySound(SoundManager.SoundType.Pass);
            yield return new WaitForSeconds(gameOverFadeOutDuration);
        }
    }
}