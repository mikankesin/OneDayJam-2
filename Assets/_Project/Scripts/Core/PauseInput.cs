using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace JamTemplate.Core
{
    /// <summary>
    /// Escキー（パッドはStartボタン）でポーズを切り替え、ポーズ画面の表示を合わせる。
    /// </summary>
    public class PauseInput : MonoBehaviour
    {
        [SerializeField] private GameManager _gameManager;
        [SerializeField] private GameObject _pausePanel;

        private void OnEnable()
        {
            if (_gameManager != null)
            {
                _gameManager.OnStateChanged += HandleStateChanged;
            }
        }

        private void Update()
        {
            if (_gameManager == null) return;
            if (!WasPausePressed()) return;

            _gameManager.TogglePause();
        }

        private void OnDisable()
        {
            if (_gameManager != null)
            {
                _gameManager.OnStateChanged -= HandleStateChanged;
            }
        }

        private void HandleStateChanged(GameManager.GameState state)
        {
            if (_pausePanel == null) return;

            _pausePanel.SetActive(state == GameManager.GameState.Paused);
        }

        private bool WasPausePressed()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            Gamepad gamepad = Gamepad.current;
            bool isKeyPressed = keyboard != null && keyboard.escapeKey.wasPressedThisFrame;
            bool isButtonPressed = gamepad != null && gamepad.startButton.wasPressedThisFrame;
            return isKeyPressed || isButtonPressed;
#else
            return Input.GetKeyDown(KeyCode.Escape);
#endif
        }
    }
}
