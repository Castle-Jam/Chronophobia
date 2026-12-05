using UnityEngine;
using UnityEngine.InputSystem;

namespace SceneManagment
{
    // Put this on an always-active GameObject in each level (e.g. the Canvas).
    // Esc (or Start on a gamepad) opens/closes the pause panel.
    // Hook the panel's buttons to Resume(), Restart() and BackToMainMenu().
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private GameObject pausePanel;

        private bool _isPaused;

        private void Start()
        {
            SetPaused(false);
        }

        private void Update()
        {
            var escPressed = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
            var startPressed = Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame;
            if (escPressed || startPressed) SetPaused(!_isPaused);
        }

        public void Resume()
        {
            SetPaused(false);
        }

        public void Restart()
        {
            SceneLoader.ReloadCurrent();
        }

        public void BackToMainMenu()
        {
            SceneLoader.Load(SceneNames.MainMenu);
        }

        private void SetPaused(bool paused)
        {
            _isPaused = paused;
            pausePanel.SetActive(paused);
            Time.timeScale = paused ? 0f : 1f; // 0 stops FixedUpdate, so players freeze
        }
    }
}
