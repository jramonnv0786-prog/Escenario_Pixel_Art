using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

// Control de plataformas 2D: caminar y correr con aceleración, salto de altura variable,
// coyote time, jump buffer y más gravedad al caer.
// Teclado: A/D o flechas para moverse, Espacio, W o flecha arriba para saltar y Shift para correr.
// Mando: stick izquierdo o cruceta para moverse, botón Sur para saltar y botón Oeste para correr.
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerController2D : MonoBehaviour
{
    private const float InputDeadZone = 0.01f;
    private const float RisingSpeedThreshold = 0.05f;

    [Header("Movimiento")]
    [SerializeField, FormerlySerializedAs("walkSpeed"), Min(0f)]
    [Tooltip("Velocidad al caminar, en tiles por segundo.")]
    private float _walkSpeed = 6f;

    [SerializeField, FormerlySerializedAs("runSpeed"), Min(0f)]
    [Tooltip("Velocidad al correr, en tiles por segundo.")]
    private float _runSpeed = 9.5f;

    [SerializeField, FormerlySerializedAs("acceleration"), Min(0f)]
    [Tooltip("Cuánto gana velocidad por segundo al moverse.")]
    private float _acceleration = 60f;

    [SerializeField, FormerlySerializedAs("deceleration"), Min(0f)]
    [Tooltip("Cuánto pierde velocidad por segundo al soltar la dirección.")]
    private float _deceleration = 70f;

    [SerializeField, FormerlySerializedAs("airControl"), Range(0f, 1f)]
    [Tooltip("Proporción de control horizontal en el aire (1 = igual que en el suelo).")]
    private float _airControl = 0.65f;

    [Header("Salto")]
    [SerializeField, FormerlySerializedAs("jumpHeight"), Min(0f)]
    [Tooltip("Altura máxima del salto, en tiles.")]
    private float _jumpHeight = 3.6f;

    [SerializeField, FormerlySerializedAs("jumpCutMultiplier"), Range(0f, 1f)]
    [Tooltip("Velocidad de subida que se conserva al soltar el botón antes de tiempo.")]
    private float _jumpCutMultiplier = 0.45f;

    [SerializeField, FormerlySerializedAs("fallGravityMultiplier"), Min(1f)]
    [Tooltip("Multiplicador de la gravedad al caer, para un salto con peso.")]
    private float _fallGravityMultiplier = 1.9f;

    [SerializeField, FormerlySerializedAs("maxFallSpeed"), Min(0f)]
    [Tooltip("Velocidad máxima de caída, en tiles por segundo.")]
    private float _maxFallSpeed = 18f;

    [SerializeField, FormerlySerializedAs("coyoteTime"), Min(0f)]
    [Tooltip("Segundos en los que aún se puede saltar después de dejar el suelo.")]
    private float _coyoteTimeSeconds = 0.1f;

    [SerializeField, FormerlySerializedAs("jumpBuffer"), Min(0f)]
    [Tooltip("Segundos que se recuerda la pulsación de salto antes de tocar el suelo.")]
    private float _jumpBufferSeconds = 0.1f;

    [Header("Suelo")]
    [SerializeField, FormerlySerializedAs("groundCheckSize")]
    [Tooltip("Tamaño de la caja que comprueba el suelo bajo los pies.")]
    private Vector2 _groundCheckSize = new Vector2(0.5f, 0.08f);

    private readonly Collider2D[] _groundHits = new Collider2D[8];

    private Rigidbody2D _rigidbody;
    private BoxCollider2D _collider;
    private ContactFilter2D _groundFilter;
    private SpriteRenderer _spriteRenderer;
    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _runAction;
    private float _baseGravity;
    private float _coyoteCounter;
    private float _jumpBufferCounter;
    private bool _isGrounded;

    public bool ControlEnabled { get; set; } = true;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _collider = GetComponent<BoxCollider2D>();
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _baseGravity = _rigidbody.gravityScale;
        _groundFilter = ContactFilter2D.noFilter; // Los triggers se descartan en CheckGround.
        CreateInputActions();
    }

    private void OnEnable()
    {
        _moveAction.Enable();
        _jumpAction.Enable();
        _runAction.Enable();
    }

    private void OnDisable()
    {
        _moveAction.Disable();
        _jumpAction.Disable();
        _runAction.Disable();
    }

    private void Update()
    {
        if (!ControlEnabled)
        {
            return;
        }

        if (_jumpAction.WasPressedThisFrame())
        {
            _jumpBufferCounter = _jumpBufferSeconds;
        }
        else
        {
            _jumpBufferCounter -= Time.deltaTime;
        }

        // Salto variable: al soltar el botón mientras sube, se corta la subida.
        if (_jumpAction.WasReleasedThisFrame() && _rigidbody.linearVelocity.y > 0f)
        {
            Vector2 velocity = _rigidbody.linearVelocity;
            _rigidbody.linearVelocity = new Vector2(velocity.x, velocity.y * _jumpCutMultiplier);
        }
    }

    private void FixedUpdate()
    {
        CheckGround();
        _coyoteCounter = _isGrounded ? _coyoteTimeSeconds : _coyoteCounter - Time.fixedDeltaTime;

        float moveInput = ControlEnabled ? _moveAction.ReadValue<float>() : 0f;
        float horizontalSpeed = CalculateHorizontalSpeed(moveInput);
        float verticalSpeed = _rigidbody.linearVelocity.y;

        if (_jumpBufferCounter > 0f && _coyoteCounter > 0f)
        {
            verticalSpeed = CalculateJumpSpeed(_jumpHeight);
            _jumpBufferCounter = 0f;
            _coyoteCounter = 0f;
            _isGrounded = false;
        }

        _rigidbody.gravityScale = verticalSpeed < 0f ? _baseGravity * _fallGravityMultiplier : _baseGravity;
        verticalSpeed = Mathf.Max(verticalSpeed, -_maxFallSpeed);
        _rigidbody.linearVelocity = new Vector2(horizontalSpeed, verticalSpeed);

        UpdateFacing(moveInput);
    }

    // Rebote al pisar a un enemigo. La altura va en tiles.
    public void Bounce(float height)
    {
        _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, CalculateJumpSpeed(height));
    }

    // Retroceso al recibir un golpe: velocidad horizontal en tiles por segundo y altura en tiles.
    public void Knockback(float horizontalSpeed, float height)
    {
        _rigidbody.linearVelocity = new Vector2(horizontalSpeed, CalculateJumpSpeed(height));
    }

    public void Stop()
    {
        _rigidbody.linearVelocity = Vector2.zero;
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
        _moveAction.AddBinding("<Gamepad>/dpad/x");

        _jumpAction = new InputAction("Jump", InputActionType.Button);
        _jumpAction.AddBinding("<Keyboard>/space");
        _jumpAction.AddBinding("<Keyboard>/w");
        _jumpAction.AddBinding("<Keyboard>/upArrow");
        _jumpAction.AddBinding("<Gamepad>/buttonSouth");

        _runAction = new InputAction("Run", InputActionType.Button);
        _runAction.AddBinding("<Keyboard>/leftShift");
        _runAction.AddBinding("<Gamepad>/buttonWest");
    }

    private float CalculateHorizontalSpeed(float moveInput)
    {
        bool isRunning = ControlEnabled && _runAction.IsPressed();
        float targetSpeed = moveInput * (isRunning ? _runSpeed : _walkSpeed);
        float rate = Mathf.Abs(targetSpeed) > InputDeadZone ? _acceleration : _deceleration;

        if (!_isGrounded)
        {
            rate *= _airControl;
        }

        return Mathf.MoveTowards(_rigidbody.linearVelocity.x, targetSpeed, rate * Time.fixedDeltaTime);
    }

    // Velocidad inicial necesaria para subir una altura dada: v = raíz(2 · g · h).
    private float CalculateJumpSpeed(float height)
    {
        return Mathf.Sqrt(2f * height * Mathf.Abs(Physics2D.gravity.y) * _baseGravity);
    }

    private void CheckGround()
    {
        // Mientras sube no cuenta como suelo; así atraviesa las plataformas de un solo sentido.
        if (_rigidbody.linearVelocity.y > RisingSpeedThreshold)
        {
            _isGrounded = false;
            return;
        }

        Vector2 feetPosition = GetFeetPosition(_collider);
        int hitCount = Physics2D.OverlapBox(feetPosition, _groundCheckSize, 0f, _groundFilter, _groundHits);
        _isGrounded = false;

        for (int i = 0; i < hitCount; i++)
        {
            Collider2D hit = _groundHits[i];

            if (hit != null && !hit.isTrigger && hit.attachedRigidbody != _rigidbody)
            {
                _isGrounded = true;
                break;
            }
        }
    }

    private Vector2 GetFeetPosition(BoxCollider2D box)
    {
        return (Vector2)transform.position + box.offset + Vector2.down * (box.size.y * 0.5f);
    }

    private void UpdateFacing(float moveInput)
    {
        if (_spriteRenderer != null && Mathf.Abs(moveInput) > InputDeadZone)
        {
            _spriteRenderer.flipX = moveInput < 0f;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!TryGetComponent(out BoxCollider2D box))
        {
            return;
        }

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(GetFeetPosition(box), _groundCheckSize);
    }
}
