using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;

public class SceneLoader : MonoBehaviour
{
    [YarnCommand("load_scene")]
    public static void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}