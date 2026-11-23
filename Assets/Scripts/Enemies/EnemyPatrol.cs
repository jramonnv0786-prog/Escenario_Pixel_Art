using UnityEngine;

// Patrulla de izquierda a derecha. Gira al chocar con una pared, con otro enemigo
// o al llegar a un borde. Solo se encarga del movimiento.
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class EnemyPatrol : MonoBehaviour
{
    private const string PlayerTag = "Player";
    private const float CheckDistance = 0.1f;
    private const float EdgeCheckDepth = 0.5f;
    private const float TurnCooldownSeconds = 0.15f;

    [Header("Movimiento")]
    [SerializeField, Min(0f)]
    [Tooltip("Velocidad de patrulla en tiles por segundo.")]
    private float _moveSpeed = 1.5f;

    [SerializeField]
    [Tooltip("Si está marcado, empieza caminando hacia la derecha.")]
    private bool _startsMovingRight;

    private readonly RaycastHit2D[] _hits = new RaycastHit2D[4];

    private Rigidbody2D _rigidbody;
    private BoxCollider2D _collider;
    private SpriteRenderer _spriteRenderer;
    private ContactFilter2D _solidFilter;
    private float _direction;
    private float _turnCooldown;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _collider = GetComponent<BoxCollider2D>();
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        // Los triggers (KillZone, Goal) no cuentan como pared ni como suelo.
        _solidFilter = new ContactFilter2D();
        _solidFilter.useTriggers = false;

        _direction = _startsMovingRight ? 1f : -1f;
        UpdateFacing();
    }

    private void FixedUpdate()
    {
        _turnCooldown -= Time.fixedDeltaTime;

        if (_turnCooldown <= 0f && (IsBlockedAhead() || IsEdgeAhead()))
        {
            Turn();
        }

        _rigidbody.linearVelocity = new Vector2(_direction * _moveSpeed, _rigidbody.linearVelocity.y);
    }

    public void Stop()
    {
        _rigidbody.linearVelocity = Vector2.zero;
        enabled = false;
    }

    public void TurnAwayFrom(Vector2 point)
    {
        float awayDirection = transform.position.x >= point.x ? 1f : -1f;

        if (!Mathf.Approximately(awayDirection, _direction))
        {
            Turn();
        }
    }

    private bool IsBlockedAhead()
    {
        Bounds bounds = _collider.bounds;
        Vector2 origin = bounds.center;
        float distance = bounds.extents.x + CheckDistance;

        return HasSolidHit(origin, new Vector2(_direction, 0f), distance);
    }

    private bool IsEdgeAhead()
    {
        // En el aire no se comprueba el borde; si no, giraría sin parar mientras cae.
        if (!IsGrounded())
        {
            return false;
        }

        Bounds bounds = _collider.bounds;
        float frontX = bounds.center.x + _direction * (bounds.extents.x + CheckDistance);
        Vector2 origin = new Vector2(frontX, bounds.min.y + CheckDistance);

        return !HasSolidHit(origin, Vector2.down, EdgeCheckDepth);
    }

    private bool IsGrounded()
    {
        Bounds bounds = _collider.bounds;
        Vector2 origin = new Vector2(bounds.center.x, bounds.min.y + CheckDistance);

        return HasSolidHit(origin, Vector2.down, CheckDistance * 2f);
    }

    private bool HasSolidHit(Vector2 origin, Vector2 direction, float distance)
    {
        int hitCount = Physics2D.Raycast(origin, direction, _solidFilter, _hits, distance);

        for (int i = 0; i < hitCount; i++)
        {
            Collider2D hitCollider = _hits[i].collider;

            // El jugador no hace girar al enemigo: el contacto lo resuelve EnemyStomp.
            if (hitCollider == _collider || hitCollider.isTrigger || hitCollider.CompareTag(PlayerTag))
            {
                continue;
            }

            return true;
        }

        return false;
    }

    private void Turn()
    {
        _direction = -_direction;
        _turnCooldown = TurnCooldownSeconds;
        UpdateFacing();
    }

    private void UpdateFacing()
    {
        // El sprite original mira a la derecha.
        if (_spriteRenderer != null)
        {
            _spriteRenderer.flipX = _direction < 0f;
        }
    }
}
