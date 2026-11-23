using UnityEngine;

// Punto B: al entrar el jugador en el trigger, se completa el nivel.
public class Goal : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController2D>() != null && LevelManager.Instance != null)
        {
            LevelManager.Instance.CompleteLevel();
        }
    }
}
