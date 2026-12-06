using Unity.VectorGraphics;
using UnityEngine;

namespace SceneManagment
{
    // Put this on any GameObject in the MainMenu scene,
    // then hook the buttons' OnClick events to Play() and Quit().
    public class MainMenu : MonoBehaviour
    {
        public void Play()
        {
            SceneLoader.Load(SceneNames.Level01);
        }

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void Credits()
        {
            SceneLoader.Load(SceneNames.Credits);
        }

        public void Menu()
        {
            SceneLoader.Load(SceneNames.MainMenu);
        }
    }
}
