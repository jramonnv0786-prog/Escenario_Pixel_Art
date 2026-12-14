using UnityEngine;

// Enemigo escarabajo: patrulla de un lado a otro y gira al chocar con una pared o al llegar a un borde.
// Si el jugador le cae encima, muere aplastado; si le toca de lado, el jugador recibe un golpe.
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(Animator))]
[RequireComponent(typeof(AudioSource))]
public class Enemy : MonoBehaviour
{
    private const string SquashTrigger = "Squash";

    [Header("Movimiento")]
    [SerializeField, Min(0f)]
    [Tooltip("Velocidad de patrulla, en tiles por segundo.")]
    private float _moveSpeed = 1.5f;

    [SerializeField]
    [Tooltip("Si está marcado, empieza andando hacia la derecha.")]
    private bool _startsMovingRight;

    [Header("Pisotón")]
    [SerializeField, Min(0f)]
    [Tooltip("Altura del rebote del jugador al pisarlo, en tiles.")]
    private float _bounceHeight = 2f;

    [SerializeField, Min(0f)]
    [Tooltip("Segundos que se ve aplastado antes de desaparecer.")]
    private float _removeDelaySeconds = 0.5f;

    [SerializeField]
    private AudioClip _stompSound;

    private Rigidbody2D _rigidbody;
    private BoxCollider2D _collider;
    private SpriteRenderer _spriteRenderer;
    private float _direction;
    private bool _isDead;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _collider = GetComponent<BoxCollider2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _direction = _startsMovingRight ? 1f : -1f;
        _spriteRenderer.flipX = _direction < 0f;
    }

    private void FixedUpdate()
    {
        if (_isDead)
        {
            return;
        }

        if (IsEdgeAhead())
        {
            Turn();
        }

        _rigidbody.linearVelocity = new Vector2(_direction * _moveSpeed, _rigidbody.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_isDead)
        {
            return;
        }

        if (collision.gameObject.TryGetComponent(out PlayerController2D player))
        {
            // Pisotón si los pies del jugador están por encima de la mitad del enemigo.
            if (collision.collider.bounds.min.y >= _collider.bounds.center.y)
            {
                Die();
                player.Bounce(_bounceHeight);
            }
            else
            {
                player.TakeDamage(transform.position);
                Turn();
            }

            return;
        }

        // Si choca de frente con una pared u otro enemigo, se da la vuelta.
        if (collision.GetContact(0).normal.x * _direction < -0.5f)
        {
            Turn();
        }
    }

    private bool IsEdgeAhead()
    {
        // Mientras cae no hay borde que comprobar.
        if (Mathf.Abs(_rigidbody.linearVelocity.y) > 0.01f)
        {
            return false;
        }

        Bounds bounds = _collider.bounds;
        Vector2 front = new Vector2(bounds.center.x + _direction * (bounds.extents.x + 0.1f), bounds.min.y + 0.1f);
        return Physics2D.Raycast(front, Vector2.down, 0.5f).collider == null;
    }

    private void Turn()
    {
        _direction = -_direction;
        _spriteRenderer.flipX = _direction < 0f;
    }

    private void Die()
    {
        _isDead = true;
        GetComponent<Animator>().SetTrigger(SquashTrigger);
        GetComponent<AudioSource>().PlayOneShot(_stompSound);

        // Sin collider caería por el suelo, así que se queda quieto en el sitio.
        _collider.enabled = false;
        _rigidbody.bodyType = RigidbodyType2D.Kinematic;
        _rigidbody.linearVelocity = Vector2.zero;
        Destroy(gameObject, _removeDelaySeconds);
    }
}
