using UnityEngine;

public enum TriggerType
{
    Goal,
    KillZone,
    Coin
}

// Zonas del nivel que reaccionan cuando el jugador entra en su trigger:
// la meta (punto B), la zona de caída bajo el nivel y las monedas.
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
            case TriggerType.Coin:
                LevelManager.Instance.AddCoin();
                HideAndDestroy();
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

    private void HideAndDestroy()
    {
        // La moneda desaparece al momento, pero el objeto espera a que termine su sonido.
        GetComponent<Collider2D>().enabled = false;
        GetComponent<SpriteRenderer>().enabled = false;
        Destroy(gameObject, _sound != null ? _sound.length : 0f);
    }
}
