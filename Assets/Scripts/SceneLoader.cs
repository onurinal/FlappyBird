using System.Collections;
using FlappyBird.Manager;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FlappyBird
{
    public class SceneLoader : MonoBehaviour
    {
        private IEnumerator LoadSameSceneRoutine()
        {
            yield return StartCoroutine(UIManager.Instance.FadeOutGameOverPanelRoutine());
            var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentSceneIndex);
        }

        public void StartLoadSameSceneRoutine()
        {
            StartCoroutine(LoadSameSceneRoutine());
        }

        public void QuitGame()
        {
            Application.Quit();
        }
    }
}