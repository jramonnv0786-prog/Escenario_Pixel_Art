using UnityEngine;

// Salud del jugador dentro de cada vida del marcador: aguanta varios golpes de enemigo.
// Al quedarse sin salud, pide al LevelManager que reste una vida y haga el respawn.
// Basado en el ejemplo PlayerHealth de la guía de estilo de C# del módulo.
[RequireComponent(typeof(PlayerController2D), typeof(Animator), typeof(AudioSource))]
public class PlayerHealth : MonoBehaviour
{
    // Parámetro del Animator: mientras es true, el estado Hurt hace parpadear el sprite.
    private const string IsInvulnerableParameter = "IsInvulnerable";

    [Header("Salud")]
    [SerializeField, Min(1)]
    [Tooltip("Golpes de enemigo que aguanta antes de perder una vida. Muere al recibir este número de golpes.")]
    private int _maxHealth = 2;

    [SerializeField, Min(0f)]
    [Tooltip("Segundos sin recibir daño después de un golpe.")]
    private float _invulnerabilitySeconds = 1f;

    [Header("Retroceso")]
    [SerializeField, Min(0f)]
    [Tooltip("Velocidad horizontal con la que sale despedido, en tiles por segundo.")]
    private float _knockbackSpeed = 5f;

    [SerializeField, Min(0f)]
    [Tooltip("Altura del salto de retroceso, en tiles.")]
    private float _knockbackHeight = 1f;

    [Header("Sonido")]
    [SerializeField]
    [Tooltip("Efecto que suena al recibir un golpe.")]
    private AudioClip _hurtSound;

    private PlayerController2D _controller;
    private Animator _animator;
    private AudioSource _audioSource;
    private int _currentHealth;
    private float _invulnerableTimer;

    public bool IsDead => _currentHealth == 0;
    public bool IsInvulnerable => _invulnerableTimer > 0f;

    private void Awake()
    {
        _controller = GetComponent<PlayerController2D>();
        _animator = GetComponent<Animator>();
        _audioSource = GetComponent<AudioSource>();
        _maxHealth = Mathf.Max(1, _maxHealth);
    }

    private void OnEnable()
    {
        // El LevelManager desactiva y reactiva al jugador en el respawn: vuelve con la salud llena.
        _currentHealth = _maxHealth;
        _invulnerableTimer = 0f;
    }

    private void Update()
    {
        if (_invulnerableTimer > 0f)
        {
            _invulnerableTimer -= Time.deltaTime;
        }

        _animator.SetBool(IsInvulnerableParameter, IsInvulnerable);
    }

    public void TakeDamage(int damageAmount, Vector2 damageSource)
    {
        if (damageAmount <= 0 || IsDead || IsInvulnerable)
        {
            return;
        }

        _currentHealth = Mathf.Max(0, _currentHealth - damageAmount);
        _audioSource.PlayOneShot(_hurtSound);

        if (IsDead)
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.KillPlayer();
            }

            return;
        }

        _invulnerableTimer = _invulnerabilitySeconds;

        // Sale despedido en sentido contrario al enemigo.
        float pushDirection = transform.position.x >= damageSource.x ? 1f : -1f;
        _controller.Knockback(pushDirection * _knockbackSpeed, _knockbackHeight);
    }
}
