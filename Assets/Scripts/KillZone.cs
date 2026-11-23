using UnityEngine;

/// Caer aquí = perder una vida.
public class KillZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController2D>()) LevelManager.Instance?.KillPlayer();
    }
}
