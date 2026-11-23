using UnityEngine;

/// Cámara que sigue al jugador en horizontal, con límites de nivel.
/// (Sustituible por Cinemachine 2D más adelante.)
[DefaultExecutionOrder(500)] // antes que ParallaxLayer (1000)
public class CameraFollow2D : MonoBehaviour
{
    public Transform target;
    public float minX = 10f, maxX = 50f;   // nivel de 60 tiles con vista de 20
    public float fixedY = 5.625f;
    public float lookAhead = 1.5f;
    public float smoothTime = 0.12f;

    float velX, lookDir = 1f;

    void LateUpdate()
    {
        if (!target) return;
        var rb = target.GetComponent<Rigidbody2D>();
        if (rb && Mathf.Abs(rb.linearVelocity.x) > 0.5f) lookDir = Mathf.Sign(rb.linearVelocity.x);
        float goal = Mathf.Clamp(target.position.x + lookDir * lookAhead, minX, maxX);
        float x = Mathf.SmoothDamp(transform.position.x, goal, ref velX, smoothTime);
        transform.position = new Vector3(x, fixedY, transform.position.z);
    }
}
