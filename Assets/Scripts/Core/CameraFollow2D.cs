using UnityEngine;
using UnityEngine.Serialization;

// Cámara que sigue al jugador en horizontal, con límites de nivel y un poco de anticipación.
// Se podrá sustituir por Cinemachine 2D más adelante.
[DefaultExecutionOrder(500)] // Antes que ParallaxLayer (1000), que depende de la posición de la cámara.
public class CameraFollow2D : MonoBehaviour
{
    private const float MinSpeedToChangeLook = 0.5f;

    [SerializeField, FormerlySerializedAs("target")]
    [Tooltip("Objeto al que sigue la cámara (el jugador).")]
    private Transform _target;

    [Header("Límites")]
    [SerializeField, FormerlySerializedAs("minX")]
    [Tooltip("X mínima del centro de la cámara. Nivel de 60 tiles con una vista de 20.")]
    private float _minX = 10f;

    [SerializeField, FormerlySerializedAs("maxX")]
    [Tooltip("X máxima del centro de la cámara.")]
    private float _maxX = 50f;

    [SerializeField, FormerlySerializedAs("fixedY")]
    [Tooltip("Altura fija de la cámara.")]
    private float _fixedY = 5.625f;

    [Header("Movimiento")]
    [SerializeField, FormerlySerializedAs("lookAhead"), Min(0f)]
    [Tooltip("Tiles que la cámara se adelanta en la dirección en la que va el jugador.")]
    private float _lookAhead = 1.5f;

    [SerializeField, FormerlySerializedAs("smoothTime"), Min(0f)]
    [Tooltip("Segundos aproximados que tarda la cámara en alcanzar su objetivo.")]
    private float _smoothTime = 0.12f;

    private Rigidbody2D _targetBody;
    private float _velocityX;
    private float _lookDirection = 1f;

    private void Awake()
    {
        if (_target != null)
        {
            _target.TryGetComponent(out _targetBody);
        }
    }

    private void LateUpdate()
    {
        if (_target == null)
        {
            return;
        }

        if (_targetBody != null && Mathf.Abs(_targetBody.linearVelocity.x) > MinSpeedToChangeLook)
        {
            _lookDirection = Mathf.Sign(_targetBody.linearVelocity.x);
        }

        float goalX = Mathf.Clamp(_target.position.x + _lookDirection * _lookAhead, _minX, _maxX);
        float x = Mathf.SmoothDamp(transform.position.x, goalX, ref _velocityX, _smoothTime);
        transform.position = new Vector3(x, _fixedY, transform.position.z);
    }
}
