using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// Vidas, respawn en el SpawnPoint (o último checkpoint) y fin de nivel.
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    public Transform spawnPoint;
    public PlayerController2D player;
    public int lives = 3;
    public float respawnDelay = 0.6f;
    public float victoryDelay = 2f;

    bool busy, finished;
    Vector3 checkpoint;

    void Awake()
    {
        Instance = this;
        if (!player) player = FindFirstObjectByType<PlayerController2D>();
        checkpoint = spawnPoint ? spawnPoint.position : player.transform.position;
        player.transform.position = checkpoint;
    }

    public void SetCheckpoint(Vector3 pos) => checkpoint = pos;

    public void KillPlayer()
    {
        if (busy || finished) return;
        StartCoroutine(Respawn());
    }

    IEnumerator Respawn()
    {
        busy = true;
        lives--;
        player.ControlEnabled = false;
        player.Stop();
        player.gameObject.SetActive(false);
        yield return new WaitForSeconds(respawnDelay);

        if (lives < 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // Game Over: reinicia el nivel
            yield break;
        }
        player.transform.position = checkpoint;
        player.gameObject.SetActive(true);
        player.ControlEnabled = true;
        busy = false;
    }

    public void CompleteLevel()
    {
        if (finished) return;
        finished = true;
        player.ControlEnabled = false;
        player.Stop();
        StartCoroutine(NextLevel());
    }

    IEnumerator NextLevel()
    {
        yield return new WaitForSeconds(victoryDelay);
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next < SceneManager.sceneCountInBuildSettings) SceneManager.LoadScene(next);
        // Si no hay más escenas, se queda mostrando el mensaje de victoria
    }

    void OnGUI()
    {
        var style = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(14, Screen.height / 30), fontStyle = FontStyle.Bold };
        GUI.Label(new Rect(16, 10, 400, 60), $"Vidas: {Mathf.Max(lives, 0)}", style);
        if (finished)
        {
            var big = new GUIStyle(style) { fontSize = Screen.height / 12, alignment = TextAnchor.MiddleCenter };
            GUI.Label(new Rect(0, 0, Screen.width, Screen.height), "¡NIVEL COMPLETADO!", big);
        }
    }
}
