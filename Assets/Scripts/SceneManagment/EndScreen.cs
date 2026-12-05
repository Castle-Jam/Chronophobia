using UnityEngine;

namespace SceneManagment
{
    // Put this on any GameObject in the EndScreen scene
    // and hook the button's OnClick to BackToMainMenu().
    public class EndScreen : MonoBehaviour
    {
        public void BackToMainMenu()
        {
            SceneLoader.Load(SceneNames.MainMenu);
        }
    }
}
