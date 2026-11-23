using UnityEngine;

// Feedback visual del daño: el sprite parpadea mientras el jugador es invulnerable.
[RequireComponent(typeof(PlayerHealth))]
public class PlayerHurtFeedback : MonoBehaviour
{
    [SerializeField, Min(1f)]
    [Tooltip("Parpadeos por segundo mientras dura la invulnerabilidad.")]
    private float _blinksPerSecond = 10f;

    private PlayerHealth _health;
    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _health = GetComponent<PlayerHealth>();
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        if (_health.IsInvulnerable)
        {
            // Mitad de cada ciclo visible, mitad invisible.
            _spriteRenderer.enabled = Mathf.Repeat(Time.time * _blinksPerSecond, 1f) < 0.5f;
        }
        else if (!_spriteRenderer.enabled)
        {
            _spriteRenderer.enabled = true;
        }
    }

    private void OnDisable()
    {
        // Si muere a mitad del parpadeo, que no reaparezca invisible.
        if (_spriteRenderer != null)
        {
            _spriteRenderer.enabled = true;
        }
    }
}
