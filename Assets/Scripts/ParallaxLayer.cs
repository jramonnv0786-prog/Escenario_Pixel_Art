using UnityEngine;

/// Capa de parallax horizontal, infinita y "pixel perfect".
/// Ponla en un GameObject con SpriteRenderer (Draw Mode = Tiled, ancho = 3 x ancho del sprite).
/// factor: 0 = se mueve con el mundo (terreno) · 1 = pegada a la cámara (cielo).
/// Valores orientativos: Cielo 0.95 · Montañas 0.8 · Bosque/torres 0.5
[DefaultExecutionOrder(1000)]
public class ParallaxLayer : MonoBehaviour
{
    [Range(0f, 1f)] public float factor = 0.5f;
    public bool repetirHorizontal = true;
    public bool seguirVertical = false;
    public int pixelsPerUnit = 16;

    Transform cam;
    Vector3 startPos;
    Vector3 camStart;
    float spriteWidth;

    void Start()
    {
        cam = Camera.main.transform;
        startPos = transform.position;
        camStart = cam.position;
        var sr = GetComponent<SpriteRenderer>();
        if (sr && sr.sprite) spriteWidth = sr.sprite.bounds.size.x;
    }

    void LateUpdate()
    {
        Vector3 delta = cam.position - camStart;
        float x = startPos.x + delta.x * factor;
        float y = startPos.y + (seguirVertical ? delta.y * factor : 0f);

        if (repetirHorizontal && spriteWidth > 0f)
        {
            // Cuánto se ha "quedado atrás" la capa respecto a la cámara
            float rel = cam.position.x - x;
            if (rel > spriteWidth)  startPos.x += spriteWidth;
            if (rel < -spriteWidth) startPos.x -= spriteWidth;
            x = startPos.x + delta.x * factor;
        }

        // Ajuste a la rejilla de píxeles: evita el "temblor" de subpíxel
        float u = 1f / pixelsPerUnit;
        transform.position = new Vector3(Mathf.Round(x / u) * u, Mathf.Round(y / u) * u, transform.position.z);
    }
}
