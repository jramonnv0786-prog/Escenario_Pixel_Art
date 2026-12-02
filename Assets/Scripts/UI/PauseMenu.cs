using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Menú de pausa: se abre y se cierra con Escape (o Start en el mando).
// Pausar es poner Time.timeScale a 0: así se paran la física, los enemigos y los temporizadores.
public class PauseMenu : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField]
    [Tooltip("Panel con los botones de pausa. Se oculta al empezar.")]
    private GameObject _pausePanel;

    [SerializeField]
    [Tooltip("Botón seleccionado al abrir la pausa, para poder usarla con teclado o mando.")]
    private GameObject _firstSelectedButton;

    [Header("Escenas")]
    [SerializeField]
    private string _mainMenuScene = "01_MainMenu";

    private bool _isPaused;

    private void Start()
    {
        _pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (!WasPausePressed())
        {
            return;
        }

        if (_isPaused)
        {
            Resume();
        }
        else if (!LevelManager.Instance.IsLevelComplete)
        {
            Pause();
        }
    }

    public void Resume()
    {
        SetPaused(false);
    }

    public void RestartLevel()
    {
        SetPaused(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        SetPaused(false);
        SceneManager.LoadScene(_mainMenuScene);
    }

    private void Pause()
    {
        SetPaused(true);
        EventSystem.current.SetSelectedGameObject(_firstSelectedButton);
    }

    private void SetPaused(bool paused)
    {
        _isPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;
        _pausePanel.SetActive(paused);
    }

    private static bool WasPausePressed()
    {
        bool isKeyboardPressed = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        bool isGamepadPressed = Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame;
        return isKeyboardPressed || isGamepadPressed;
    }
}
