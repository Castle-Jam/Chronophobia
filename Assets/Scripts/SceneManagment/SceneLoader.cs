using UnityEngine.SceneManagement;

namespace SceneManagment
{
    // Call these from anywhere, e.g. SceneLoader.Load(SceneNames.Level01).
    // Static class: no GameObject is needed in the scene.
    public static class SceneLoader
    {
        public static void Load(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }

        public static void ReloadCurrent()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        // Loads the next scene in the Build Profile scene list.
        // Goes back to the main menu after the last scene.
        public static void LoadNext()
        {
            var nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextIndex < SceneManager.sceneCountInBuildSettings)
                SceneManager.LoadScene(nextIndex);
            else
                Load(SceneNames.MainMenu);
        }
    }
}
