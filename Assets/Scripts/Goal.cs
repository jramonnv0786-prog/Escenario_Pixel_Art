using UnityEngine;

/// Punto B: completa el nivel.
public class Goal : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController2D>()) LevelManager.Instance?.CompleteLevel();
    }
}
