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

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController2D>() == null || LevelManager.Instance == null)
        {
            return;
        }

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
                Destroy(gameObject);
                break;
        }
    }
}
