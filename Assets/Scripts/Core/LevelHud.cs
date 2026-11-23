using UnityEngine;

// Marcador en pantalla: vidas y mensaje de nivel completado.
// Usa OnGUI de forma provisional; se sustituirá por un Canvas cuando hagamos la interfaz.
[RequireComponent(typeof(LevelManager))]
public class LevelHud : MonoBehaviour
{
    private const string LevelCompleteMessage = "¡NIVEL COMPLETADO!";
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

        if (!_levelManager.IsLevelComplete)
        {
            return;
        }

        GUIStyle messageStyle = new GUIStyle(labelStyle)
        {
            fontSize = Screen.height / 12,
            alignment = TextAnchor.MiddleCenter
        };

        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), LevelCompleteMessage, messageStyle);
    }
}
