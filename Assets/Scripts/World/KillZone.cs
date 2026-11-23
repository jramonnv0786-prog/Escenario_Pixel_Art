using UnityEngine;

// Zona bajo el nivel: si el jugador cae en ella, pierde una vida directamente.
public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController2D>() != null && LevelManager.Instance != null)
        {
            LevelManager.Instance.KillPlayer();
        }
    }
}
