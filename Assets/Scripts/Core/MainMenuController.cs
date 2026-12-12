using UnityEngine;
using UnityEngine.SceneManagement;

namespace OnlyTheNow
{
    public sealed class MainMenuController : MonoBehaviour
    {
        private bool startingRun;

        private void Awake()
        {
            Time.timeScale = 1f;
        }

        public void Play()
        {
            if (startingRun)
                return;

            startingRun = true;
            SceneManager.LoadScene("Game");
        }

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }
    }
}
