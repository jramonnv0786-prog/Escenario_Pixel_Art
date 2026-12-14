using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

// Jugador: se mueve (andar, correr y salto de altura variable) y tiene salud.
// Aguanta varios golpes por vida; al quedarse sin salud, el LevelManager le quita una vida.
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(AudioSource))]
[RequireComponent(typeof(Animator))]
public class PlayerController2D : MonoBehaviour
{
    private const string IsInvulnerableParameter = "IsInvulnerable";

    [Header("Movimiento")]
    [SerializeField, Min(0f)]
    [Tooltip("Velocidad al caminar, en tiles por segundo.")]
    private float _walkSpeed = 6f;

    [SerializeField, Min(0f)]
    [Tooltip("Velocidad al correr (manteniendo Shift).")]
    private float _runSpeed = 9.5f;

    [SerializeField, Min(0f)]
    [Tooltip("Cuánta velocidad gana o pierde por segundo.")]
    private float _acceleration = 60f;

    [Header("Salto")]
    [SerializeField, Min(0f)]
    [Tooltip("Altura máxima del salto, en tiles.")]
    private float _jumpHeight = 3.6f;

    [SerializeField, Range(0f, 1f)]
    [Tooltip("Parte de la velocidad de subida que queda si se suelta el botón antes de tiempo.")]
    private float _jumpCutMultiplier = 0.45f;

    [SerializeField]
    [Tooltip("Tamaño de la caja que comprueba el suelo bajo los pies.")]
    private Vector2 _groundCheckSize = new Vector2(0.5f, 0.08f);

    [Header("Salud")]
    [SerializeField, Min(1)]
    [Tooltip("Golpes de enemigo que aguanta en cada vida.")]
    private int _maxHealth = 2;

    [SerializeField, Min(0f)]
    [Tooltip("Segundos sin recibir daño después de un golpe.")]
    private float _invulnerabilitySeconds = 1f;

    [SerializeField, Min(0f)]
    [Tooltip("Velocidad con la que sale despedido al recibir un golpe.")]
    private float _knockbackSpeed = 5f;

    [SerializeField, Min(0f)]
    [Tooltip("Altura del pequeño salto al recibir un golpe, en tiles.")]
    private float _knockbackHeight = 1f;

    [SerializeField]
    [Tooltip("Se conecta en el Inspector al texto de salud del HUD.")]
    private UnityEvent<string> _onHealthChanged;

    [Header("Sonido")]
    [SerializeField]
    private AudioClip _jumpSound;

    [SerializeField]
    private AudioClip _hurtSound;

    private Rigidbody2D _rigidbody;
    private BoxCollider2D _collider;
    private SpriteRenderer _spriteRenderer;
    private AudioSource _audioSource;
    private Animator _animator;
    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _runAction;
    private bool _isGrounded;
    private bool _jumpRequested;
    private int _currentHealth;
    private float _invulnerableTimer;

    public bool ControlEnabled { get; set; } = true;
    public bool IsInvulnerable => _invulnerableTimer > 0f;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _collider = GetComponent<BoxCollider2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _audioSource = GetComponent<AudioSource>();
        _animator = GetComponent<Animator>();
        CreateInputActions();
    }

    private void OnEnable()
    {
        _moveAction.Enable();
        _jumpAction.Enable();
        _runAction.Enable();

        // El LevelManager desactiva y reactiva al jugador al reaparecer: vuelve con la salud llena.
        _currentHealth = _maxHealth;
        _invulnerableTimer = 0f;
        UpdateHealthText();
    }

    private void OnDisable()
    {
        _moveAction.Disable();
        _jumpAction.Disable();
        _runAction.Disable();
    }

    private void Update()
    {
        if (_invulnerableTimer > 0f)
        {
            _invulnerableTimer -= Time.deltaTime;
        }

        _animator.SetBool(IsInvulnerableParameter, IsInvulnerable);

        // En pausa (timeScale 0) no se lee el teclado.
        if (!ControlEnabled || Time.timeScale == 0f)
        {
            return;
        }

        if (_jumpAction.WasPressedThisFrame() && _isGrounded)
        {
            _jumpRequested = true;
        }

        // Salto variable: si se suelta el botón mientras sube, el salto se corta.
        if (_jumpAction.WasReleasedThisFrame() && _rigidbody.linearVelocity.y > 0f)
        {
            Vector2 velocity = _rigidbody.linearVelocity;
            _rigidbody.linearVelocity = new Vector2(velocity.x, velocity.y * _jumpCutMultiplier);
        }
    }

    private void FixedUpdate()
    {
        CheckGround();

        float moveInput = ControlEnabled ? _moveAction.ReadValue<float>() : 0f;
        bool isRunning = ControlEnabled && _runAction.IsPressed();
        float targetSpeed = moveInput * (isRunning ? _runSpeed : _walkSpeed);
        float horizontalSpeed = Mathf.MoveTowards(_rigidbody.linearVelocity.x, targetSpeed, _acceleration * Time.fixedDeltaTime);
        float verticalSpeed = _rigidbody.linearVelocity.y;

        if (_jumpRequested)
        {
            verticalSpeed = CalculateJumpSpeed(_jumpHeight);
            _jumpRequested = false;
            _audioSource.PlayOneShot(_jumpSound);
        }

        _rigidbody.linearVelocity = new Vector2(horizontalSpeed, verticalSpeed);

        if (moveInput != 0f)
        {
            _spriteRenderer.flipX = moveInput < 0f;
        }
    }

    // Rebote al pisar a un enemigo. La altura va en tiles.
    public void Bounce(float height)
    {
        _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, CalculateJumpSpeed(height));
    }

    public void Stop()
    {
        _rigidbody.linearVelocity = Vector2.zero;
    }

    public void TakeDamage(Vector2 damageSource)
    {
        // Sin control (nivel terminado o reapareciendo) no recibe golpes.
        if (!ControlEnabled || IsInvulnerable || _currentHealth <= 0)
        {
            return;
        }

        _currentHealth--;
        _audioSource.PlayOneShot(_hurtSound);
        UpdateHealthText();

        if (_currentHealth == 0)
        {
            LevelManager.Instance.KillPlayer();
            return;
        }

        _invulnerableTimer = _invulnerabilitySeconds;

        // Sale despedido en sentido contrario al enemigo.
        float pushDirection = transform.position.x >= damageSource.x ? 1f : -1f;
        _rigidbody.linearVelocity = new Vector2(pushDirection * _knockbackSpeed, CalculateJumpSpeed(_knockbackHeight));
    }

    private void CreateInputActions()
    {
        _moveAction = new InputAction("Move", InputActionType.Value);
        _moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Positive", "<Keyboard>/d");
        _moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/leftArrow")
            .With("Positive", "<Keyboard>/rightArrow");
        _moveAction.AddBinding("<Gamepad>/leftStick/x");

        _jumpAction = new InputAction("Jump", InputActionType.Button);
        _jumpAction.AddBinding("<Keyboard>/space");
        _jumpAction.AddBinding("<Keyboard>/w");
        _jumpAction.AddBinding("<Keyboard>/upArrow");
        _jumpAction.AddBinding("<Gamepad>/buttonSouth");

        _runAction = new InputAction("Run", InputActionType.Button);
        _runAction.AddBinding("<Keyboard>/leftShift");
        _runAction.AddBinding("<Gamepad>/buttonWest");
    }

    // Velocidad inicial para subir una altura: v = raíz(2 · g · h).
    private float CalculateJumpSpeed(float height)
    {
        return Mathf.Sqrt(2f * height * Mathf.Abs(Physics2D.gravity.y) * _rigidbody.gravityScale);
    }

    private void CheckGround()
    {
        _isGrounded = false;

        // Mientras sube no cuenta como suelo; así atraviesa las plataformas de un solo sentido.
        if (_rigidbody.linearVelocity.y > 0.05f)
        {
            return;
        }

        Vector2 feetPosition = (Vector2)transform.position + _collider.offset + Vector2.down * (_collider.size.y * 0.5f);

        foreach (Collider2D hit in Physics2D.OverlapBoxAll(feetPosition, _groundCheckSize, 0f))
        {
            if (hit != _collider && !hit.isTrigger)
            {
                _isGrounded = true;
                return;
            }
        }
    }

    private void UpdateHealthText()
    {
        _onHealthChanged.Invoke($"SALUD {_currentHealth}/{_maxHealth}");
    }
}
