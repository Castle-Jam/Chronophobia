using UnityEngine;
using UnityEngine.SceneManagement;

namespace SceneManagment
{
    // Call these from anywhere, e.g. SceneLoader.Load(SceneNames.Level01).
    // Static class: no GameObject is needed in the scene.
    public static class SceneLoader
    {
        public static void Load(string sceneName)
        {
            Time.timeScale = 1f; // in case we leave a paused scene
            SceneManager.LoadScene(sceneName);
        }

        public static void ReloadCurrent()
        {
            Load(SceneManager.GetActiveScene().name);
        }

        // Loads the next scene in the Build Profile scene list.
        // Goes back to the main menu after the last scene.
        public static void LoadNext()
        {
            var nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextIndex >= SceneManager.sceneCountInBuildSettings)
            {
                Load(SceneNames.MainMenu);
                return;
            }

            Time.timeScale = 1f;
            SceneManager.LoadScene(nextIndex);
        }
    }
}
