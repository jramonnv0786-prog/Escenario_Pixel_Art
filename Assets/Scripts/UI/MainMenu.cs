using UnityEngine;
using UnityEngine.SceneManagement;

// Botones del menú principal. Cada método se enlaza en el OnClick del botón desde el Inspector.
public class MainMenu : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Escena del primer nivel, con el mismo nombre que en Build Profiles.")]
    private string _firstLevelScene = "02_Level01";

    public void PlayGame()
    {
        SceneManager.LoadScene(_firstLevelScene);
    }

    public void QuitGame()
    {
        // Application.Quit no hace nada dentro del editor, así que ahí se para el modo Play.
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
