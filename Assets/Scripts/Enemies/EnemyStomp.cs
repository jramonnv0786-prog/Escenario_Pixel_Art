using System.Collections;
using UnityEngine;

// Resuelve el contacto con el jugador:
// si le cae encima, el enemigo muere y el jugador rebota;
// si le toca de lado, le hace daño (PlayerHealth decide cuándo pierde la vida).
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(EnemyPatrol))]
public class EnemyStomp : MonoBehaviour
{
    [Header("Pisotón")]
    [SerializeField, Min(0f)]
    [Tooltip("Altura del rebote del jugador al pisar al enemigo, en tiles.")]
    private float _bounceHeight = 2f;

    [Header("Daño")]
    [SerializeField, Min(1)]
    [Tooltip("Salud que quita al jugador al tocarle de lado.")]
    private int _contactDamage = 1;

    [Header("Muerte")]
    [SerializeField, Min(0f)]
    [Tooltip("Segundos que se ve el enemigo aplastado antes de desaparecer.")]
    private float _removeDelaySeconds = 0.5f;

    [Header("Referencias")]
    [SerializeField]
    [Tooltip("Sprite que se muestra cuando el enemigo queda aplastado.")]
    private Sprite _squashedSprite;

    private Rigidbody2D _rigidbody;
    private BoxCollider2D _collider;
    private EnemyPatrol _patrol;
    private SpriteRenderer _spriteRenderer;
    private SpriteFlipbook _flipbook;
    private bool _isDead;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _collider = GetComponent<BoxCollider2D>();
        _patrol = GetComponent<EnemyPatrol>();
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _flipbook = GetComponentInChildren<SpriteFlipbook>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_isDead)
        {
            return;
        }

        if (!collision.gameObject.TryGetComponent(out PlayerController2D player))
        {
            return;
        }

        if (IsStompedBy(collision.collider))
        {
            Die();
            player.Bounce(_bounceHeight);
            return;
        }

        HurtPlayer(player, collision.collider);
    }

    private void HurtPlayer(PlayerController2D player, Collider2D playerCollider)
    {
        if (!player.TryGetComponent(out PlayerHealth health))
        {
            // Sin PlayerHealth en el jugador, el contacto sigue costando una vida entera.
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.KillPlayer();
            }

            return;
        }

        if (!health.IsInvulnerable)
        {
            health.TakeDamage(_contactDamage, transform.position);
            _patrol.TurnAwayFrom(player.transform.position);
        }

        if (health.IsInvulnerable)
        {
            StartCoroutine(IgnorePlayerWhileInvulnerable(playerCollider, health));
        }
    }

    private IEnumerator IgnorePlayerWhileInvulnerable(Collider2D playerCollider, PlayerHealth health)
    {
        // Mientras parpadea, el jugador atraviesa al enemigo en lugar de seguir pegado a él.
        Physics2D.IgnoreCollision(_collider, playerCollider, true);

        while (health != null && health.IsInvulnerable)
        {
            yield return null;
        }

        if (_collider != null && playerCollider != null)
        {
            Physics2D.IgnoreCollision(_collider, playerCollider, false);
        }
    }

    private bool IsStompedBy(Collider2D playerCollider)
    {
        // Cuenta como pisotón si los pies del jugador están por encima de la mitad del enemigo.
        return playerCollider.bounds.min.y >= _collider.bounds.center.y;
    }

    private void Die()
    {
        _isDead = true;
        _patrol.Stop();

        if (_flipbook != null)
        {
            _flipbook.Stop();
        }

        if (_squashedSprite != null)
        {
            _spriteRenderer.sprite = _squashedSprite;
        }

        // Sin collider caería por el suelo, así que se congela en el sitio.
        _collider.enabled = false;
        _rigidbody.bodyType = RigidbodyType2D.Kinematic;
        _rigidbody.linearVelocity = Vector2.zero;

        Destroy(gameObject, _removeDelaySeconds);
    }
}
