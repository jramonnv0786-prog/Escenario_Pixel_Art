using UnityEngine;
using UnityEngine.Serialization;

// Capa de fondo con parallax horizontal, infinita y ajustada a la rejilla de píxeles.
// Va en un GameObject con SpriteRenderer en Draw Mode Tiled, con 3 veces el ancho del sprite.
// Factor: 0 = se mueve con el mundo (terreno) y 1 = pegada a la cámara (cielo).
// Valores de este nivel: Cielo 0.95, Montañas 0.8 y Bosque 0.5.
[DefaultExecutionOrder(1000)] // Después de CameraFollow2D, para usar la posición final de la cámara.
public class ParallaxLayer : MonoBehaviour
{
    private const int PixelsPerUnit = 16;

    [SerializeField, FormerlySerializedAs("factor"), Range(0f, 1f)]
    [Tooltip("0 = se mueve con el mundo, 1 = pegada a la cámara.")]
    private float _factor = 0.5f;

    private Transform _camera;
    private Vector3 _startPosition;
    private Vector3 _cameraStartPosition;
    private float _spriteWidth;

    private void Start()
    {
        _camera = Camera.main.transform;
        _startPosition = transform.position;
        _cameraStartPosition = _camera.position;

        if (TryGetComponent(out SpriteRenderer spriteRenderer) && spriteRenderer.sprite != null)
        {
            _spriteWidth = spriteRenderer.sprite.bounds.size.x;
        }
    }

    private void LateUpdate()
    {
        float cameraOffsetX = _camera.position.x - _cameraStartPosition.x;
        float x = _startPosition.x + cameraOffsetX * _factor;

        if (_spriteWidth > 0f)
        {
            // Si la capa se queda un sprite por detrás o por delante de la cámara, salta un sprite.
            float distanceToCamera = _camera.position.x - x;

            if (distanceToCamera > _spriteWidth)
            {
                _startPosition.x += _spriteWidth;
            }

            if (distanceToCamera < -_spriteWidth)
            {
                _startPosition.x -= _spriteWidth;
            }

            x = _startPosition.x + cameraOffsetX * _factor;
        }

        transform.position = new Vector3(SnapToPixel(x), SnapToPixel(_startPosition.y), transform.position.z);
    }

    // Ajuste a la rejilla de píxeles: evita el temblor de subpíxel.
    private static float SnapToPixel(float value)
    {
        return Mathf.Round(value * PixelsPerUnit) / PixelsPerUnit;
    }
}
