using UnityEngine;

// Animación sencilla por fotogramas: cambia el sprite del SpriteRenderer en bucle.
// Basta para un enemigo de 2 fotogramas. Para personajes con estados (Idle, Run, Jump)
// usaremos un Animator.
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteFlipbook : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Fotogramas de la animación, en orden.")]
    private Sprite[] _frames;

    [SerializeField, Min(0.1f)]
    [Tooltip("Fotogramas por segundo.")]
    private float _framesPerSecond = 6f;

    private SpriteRenderer _spriteRenderer;
    private float _timer;
    private int _currentFrame;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (_frames == null || _frames.Length == 0)
        {
            return;
        }

        float frameDuration = 1f / _framesPerSecond;
        _timer += Time.deltaTime;

        while (_timer >= frameDuration)
        {
            _timer -= frameDuration;
            _currentFrame = (_currentFrame + 1) % _frames.Length;
            _spriteRenderer.sprite = _frames[_currentFrame];
        }
    }

    public void Stop()
    {
        enabled = false;
    }
}
