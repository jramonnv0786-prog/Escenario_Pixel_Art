// Menú: Tools > Pixel Art > Crear jugador y lógica del nivel
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class PlayerSetup
{
    [MenuItem("Tools/Pixel Art/Crear jugador y lógica del nivel")]
    public static void Setup()
    {
        var root = GameObject.Find("Nivel_Ruinas");
        if (!root) { Debug.LogError("[Jugador] Primero construye el nivel (Tools > Pixel Art > Construir nivel...)."); return; }
        var spawn = root.transform.Find("Logica/SpawnPoint");
        var goal = root.transform.Find("Logica/Goal");
        var kill = root.transform.Find("Logica/KillZone");

        // Material sin fricción para no quedarse pegado a las paredes
        const string matPath = PixelArtImporter.ArtFolder + "/SinFriccion.physicsMaterial2D";
        var mat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(matPath);
        if (!mat) { mat = new PhysicsMaterial2D("SinFriccion") { friction = 0f, bounciness = 0f }; AssetDatabase.CreateAsset(mat, matPath); }

        var old = GameObject.Find("Player");
        if (old) Undo.DestroyObjectImmediate(old);

        var player = new GameObject("Player");
        Undo.RegisterCreatedObjectUndo(player, "Crear jugador");
        player.tag = "Player";
        player.transform.position = spawn ? spawn.position : new Vector3(4.5f, 3f, 0f);

        var sr = player.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(PixelArtImporter.ArtFolder + "/Decor/silueta_personaje.png");
        sr.sortingOrder = 20;

        var rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.sharedMaterial = mat;

        var box = player.AddComponent<BoxCollider2D>();
        box.size = new Vector2(0.6f, 1.3f);    // ~10x21 px, la silueta mide 16x24
        box.offset = new Vector2(0f, 0.68f);   // pivote en los pies
        box.edgeRadius = 0.02f;

        var pc = player.AddComponent<PlayerController2D>();
        player.AddComponent<PlayerHealth>();        // 2 golpes de enemigo = 1 vida
        player.AddComponent<PlayerHurtFeedback>();  // parpadeo al recibir daño

        // La silueta de referencia ya no hace falta en juego
        var refSil = root.transform.Find("Decoracion/silueta_personaje");
        if (refSil) refSil.gameObject.SetActive(false);

        if (goal && !goal.GetComponent<Goal>()) goal.gameObject.AddComponent<Goal>();
        if (kill && !kill.GetComponent<KillZone>()) kill.gameObject.AddComponent<KillZone>();

        var lm = root.GetComponent<LevelManager>();
        if (!lm) lm = root.AddComponent<LevelManager>();
        lm.spawnPoint = spawn; lm.player = pc;

        var cam = Camera.main;
        if (cam)
        {
            var follow = cam.GetComponent<CameraFollow2D>();
            if (!follow) follow = cam.gameObject.AddComponent<CameraFollow2D>();
            follow.target = player.transform;
        }

        EditorSceneManager.MarkSceneDirty(player.scene);
        Selection.activeGameObject = player;
        Debug.Log("[Jugador] Listo. Play: A/D o flechas, Espacio para saltar, Shift para correr.");
    }
}
