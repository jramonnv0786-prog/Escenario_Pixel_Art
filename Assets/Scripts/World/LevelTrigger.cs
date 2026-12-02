using UnityEngine;

public enum TriggerType
{
    Goal,
    KillZone
}

// Zonas del nivel que reaccionan cuando el jugador entra en su trigger:
// la meta (punto B) y la zona de caída bajo el nivel.
public class LevelTrigger : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Qué pasa cuando el jugador entra en el trigger.")]
    private TriggerType _type;

    [SerializeField]
    [Tooltip("Efecto que suena al activarse. Opcional: necesita un AudioSource en el objeto.")]
    private AudioClip _sound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController2D>() == null || LevelManager.Instance == null)
        {
            return;
        }

        PlaySound();

        switch (_type)
        {
            case TriggerType.Goal:
                LevelManager.Instance.CompleteLevel();
                break;
            case TriggerType.KillZone:
                LevelManager.Instance.KillPlayer();
                break;
        }
    }

    private void PlaySound()
    {
        if (_sound != null && TryGetComponent(out AudioSource audioSource))
        {
            audioSource.PlayOneShot(_sound);
        }
    }
}
