using UnityEngine;
using UnityEngine.InputSystem;

/// Control de plataformas 2D: caminar/correr con aceleración, salto variable,
/// coyote time, jump buffer y más gravedad al caer.
/// Teclado: A/D o flechas, Espacio = saltar, Shift = correr.
/// Mando: stick izquierdo, botón Sur (A/X) = saltar, botón Oeste (X/□) = correr.
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Movimiento")]
    public float walkSpeed = 6f;
    public float runSpeed = 9.5f;
    public float acceleration = 60f;
    public float deceleration = 70f;
    public float airControl = 0.65f;

    [Header("Salto")]
    public float jumpHeight = 3.6f;          // en tiles
    public float jumpCutMultiplier = 0.45f;  // al soltar el botón antes
    public float fallGravityMultiplier = 1.9f;
    public float maxFallSpeed = 18f;
    public float coyoteTime = 0.1f;
    public float jumpBuffer = 0.1f;

    [Header("Suelo")]
    public Vector2 groundCheckSize = new Vector2(0.5f, 0.08f);

    public bool IsGrounded { get; private set; }
    public bool ControlEnabled { get; set; } = true;

    Rigidbody2D rb;
    BoxCollider2D box;
    SpriteRenderer sr;
    float baseGravity;
    float coyoteCounter, bufferCounter;
    bool jumpHeld;
    readonly Collider2D[] hits = new Collider2D[8];

    InputAction moveAction, jumpAction, runAction;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        baseGravity = rb.gravityScale;

        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/a").With("Positive", "<Keyboard>/d");
        moveAction.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/leftArrow").With("Positive", "<Keyboard>/rightArrow");
        moveAction.AddBinding("<Gamepad>/leftStick/x");
        moveAction.AddBinding("<Gamepad>/dpad/x");

        jumpAction = new InputAction("Jump", InputActionType.Button);
        jumpAction.AddBinding("<Keyboard>/space");
        jumpAction.AddBinding("<Keyboard>/w");
        jumpAction.AddBinding("<Keyboard>/upArrow");
        jumpAction.AddBinding("<Gamepad>/buttonSouth");

        runAction = new InputAction("Run", InputActionType.Button);
        runAction.AddBinding("<Keyboard>/leftShift");
        runAction.AddBinding("<Gamepad>/buttonWest");
    }

    void OnEnable()  { moveAction.Enable(); jumpAction.Enable(); runAction.Enable(); }
    void OnDisable() { moveAction.Disable(); jumpAction.Disable(); runAction.Disable(); }

    void Update()
    {
        if (!ControlEnabled) return;
        if (jumpAction.WasPressedThisFrame()) bufferCounter = jumpBuffer;
        else bufferCounter -= Time.deltaTime;
        jumpHeld = jumpAction.IsPressed();

        // Salto variable: al soltar mientras sube, se corta la subida
        if (jumpAction.WasReleasedThisFrame() && rb.linearVelocity.y > 0f)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
    }

    void FixedUpdate()
    {
        CheckGround();
        coyoteCounter = IsGrounded ? coyoteTime : coyoteCounter - Time.fixedDeltaTime;

        float input = ControlEnabled ? moveAction.ReadValue<float>() : 0f;
        float target = input * (ControlEnabled && runAction.IsPressed() ? runSpeed : walkSpeed);
        float rate = Mathf.Abs(target) > 0.01f ? acceleration : deceleration;
        if (!IsGrounded) rate *= airControl;
        float vx = Mathf.MoveTowards(rb.linearVelocity.x, target, rate * Time.fixedDeltaTime);
        float vy = rb.linearVelocity.y;

        if (bufferCounter > 0f && coyoteCounter > 0f)
        {
            vy = Mathf.Sqrt(2f * jumpHeight * Mathf.Abs(Physics2D.gravity.y) * baseGravity);
            bufferCounter = 0f; coyoteCounter = 0f; IsGrounded = false;
        }

        rb.gravityScale = vy < 0f ? baseGravity * fallGravityMultiplier : baseGravity;
        vy = Mathf.Max(vy, -maxFallSpeed);
        rb.linearVelocity = new Vector2(vx, vy);

        if (sr && Mathf.Abs(input) > 0.01f) sr.flipX = input < 0f;
    }

    void CheckGround()
    {
        if (rb.linearVelocity.y > 0.05f) { IsGrounded = false; return; } // subiendo a través de plataformas
        Vector2 feet = (Vector2)transform.position + box.offset + Vector2.down * (box.size.y * 0.5f);
        int n = Physics2D.OverlapBoxNonAlloc(feet, groundCheckSize, 0f, hits);
        IsGrounded = false;
        for (int i = 0; i < n; i++)
            if (hits[i] && !hits[i].isTrigger && hits[i].attachedRigidbody != rb) { IsGrounded = true; break; }
    }

    public void Bounce(float height)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Sqrt(2f * height * Mathf.Abs(Physics2D.gravity.y) * baseGravity));
    }

    /// Retroceso al recibir un golpe: velocidad horizontal en tiles/s y altura del salto en tiles.
    public void Knockback(float horizontalSpeed, float height)
    {
        float verticalSpeed = Mathf.Sqrt(2f * height * Mathf.Abs(Physics2D.gravity.y) * baseGravity);
        rb.linearVelocity = new Vector2(horizontalSpeed, verticalSpeed);
    }

    public void Stop() { rb.linearVelocity = Vector2.zero; }

    void OnDrawGizmosSelected()
    {
        var b = GetComponent<BoxCollider2D>(); if (!b) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube((Vector2)transform.position + b.offset + Vector2.down * (b.size.y * 0.5f), groundCheckSize);
    }
}
