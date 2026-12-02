using UnityEngine;

// Marcador provisional con las vidas. Se sustituirá por un Canvas en el paso del HUD.
[RequireComponent(typeof(LevelManager))]
public class LevelHud : MonoBehaviour
{
    private const int MinFontSize = 14;

    private LevelManager _levelManager;

    private void Awake()
    {
        _levelManager = GetComponent<LevelManager>();
    }

    private void OnGUI()
    {
        GUIStyle labelStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.Max(MinFontSize, Screen.height / 30),
            fontStyle = FontStyle.Bold
        };

        GUI.Label(new Rect(16, 10, 400, 60), $"Vidas: {Mathf.Max(_levelManager.Lives, 0)}", labelStyle);
    }
}
