using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

// Reglas del nivel: vidas, reaparición en el SpawnPoint y final del nivel.
public class LevelManager : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField]
    [Tooltip("Punto A: donde aparece el jugador al empezar y al perder una vida.")]
    private Transform _spawnPoint;

    [SerializeField]
    [Tooltip("Si se deja vacío, se busca el PlayerController2D de la escena.")]
    private PlayerController2D _player;

    [Header("Reglas")]
    [SerializeField, Min(0)]
    [Tooltip("Vidas extra. Al perder una vida con 0, el nivel se reinicia.")]
    private int _lives = 3;

    [SerializeField, Min(0f)]
    [Tooltip("Segundos entre perder una vida y reaparecer.")]
    private float _respawnDelaySeconds = 0.6f;

    [Header("Eventos (se conectan en el Inspector)")]
    [SerializeField]
    [Tooltip("Texto de vidas del HUD.")]
    private UnityEvent<string> _onLivesChanged;

    [SerializeField]
    [Tooltip("Qué pasa al llegar a la meta. Se conecta en el Inspector: mostrar el panel final.")]
    private UnityEvent _onLevelCompleted;

    private Vector3 _respawnPosition;
    private bool _isRespawning;
    private bool _isLevelComplete;

    public static LevelManager Instance { get; private set; }

    public int Lives => _lives;
    public bool IsLevelComplete => _isLevelComplete;

    private void Awake()
    {
        Instance = this;

        if (_player == null)
        {
            _player = FindAnyObjectByType<PlayerController2D>();
        }

        _respawnPosition = _spawnPoint != null ? _spawnPoint.position : _player.transform.position;
        _player.transform.position = _respawnPosition;
    }

    private void Start()
    {
        UpdateLivesText();
    }

    public void KillPlayer()
    {
        if (_isRespawning || _isLevelComplete)
        {
            return;
        }

        StartCoroutine(RespawnRoutine());
    }

    public void CompleteLevel()
    {
        if (_isLevelComplete)
        {
            return;
        }

        _isLevelComplete = true;
        _player.ControlEnabled = false;
        _player.Stop();
        _onLevelCompleted.Invoke();
    }

    private IEnumerator RespawnRoutine()
    {
        _isRespawning = true;
        _lives--;
        UpdateLivesText();
        _player.ControlEnabled = false;
        _player.Stop();
        _player.gameObject.SetActive(false);

        yield return new WaitForSeconds(_respawnDelaySeconds);

        if (_lives < 0)
        {
            // Game Over: se reinicia el nivel.
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            yield break;
        }

        _player.transform.position = _respawnPosition;
        _player.gameObject.SetActive(true);
        _player.ControlEnabled = true;
        _isRespawning = false;
    }

    private void UpdateLivesText()
    {
        _onLivesChanged.Invoke($"VIDAS {Mathf.Max(_lives, 0)}");
    }
}
