using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Botones de los menús y pausa con Escape (o Start en el mando).
// En el menú principal el panel de pausa se deja vacío y la pausa no se usa.
// Pausar es poner Time.timeScale a 0: así se paran la física, los enemigos y los temporizadores.
public class MenuController : MonoBehaviour
{
    [Header("Escenas")]
    [SerializeField]
    [Tooltip("Escena que carga el botón Jugar.")]
    private string _firstLevelScene = "02_Level01";

    [SerializeField]
    [Tooltip("Escena que carga el botón Menú.")]
    private string _mainMenuScene = "01_MainMenu";

    [Header("Pausa (solo en los niveles)")]
    [SerializeField]
    [Tooltip("Panel con los botones de pausa. Vacío en el menú principal.")]
    private GameObject _pausePanel;

    [SerializeField]
    [Tooltip("Botón seleccionado al abrir la pausa, para usarla con teclado o mando.")]
    private GameObject _firstPauseButton;

    [SerializeField]
    [Tooltip("Efecto que suena al abrir la pausa. Necesita un AudioSource en el objeto.")]
    private AudioClip _pauseSound;

    private AudioSource _audioSource;
    private bool _isPaused;

    private void Awake()
    {
        // La pausa silencia todo el audio (AudioListener.pause); esta fuente se salta ese silencio
        // para que el sonido de pausa se oiga.
        if (TryGetComponent(out _audioSource))
        {
            _audioSource.ignoreListenerPause = true;
        }
    }

    private void Start()
    {
        if (_pausePanel != null)
        {
            _pausePanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (_pausePanel == null || !WasPausePressed())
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

    public void PlayGame()
    {
        SceneManager.LoadScene(_firstLevelScene);
    }

    public void QuitGame()
    {
        // Application.Quit no hace nada dentro del editor, así que ahí se para el modo Play.
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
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

        if (_audioSource != null && _pauseSound != null)
        {
            _audioSource.PlayOneShot(_pauseSound);
        }

        EventSystem.current.SetSelectedGameObject(_firstPauseButton);
    }

    private void SetPaused(bool paused)
    {
        _isPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;

        if (_pausePanel != null)
        {
            _pausePanel.SetActive(paused);
        }
    }

    private static bool WasPausePressed()
    {
        bool isKeyboardPressed = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        bool isGamepadPressed = Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame;
        return isKeyboardPressed || isGamepadPressed;
    }
}
