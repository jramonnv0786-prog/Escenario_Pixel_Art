// Menú: Tools > Pixel Art > Crear jugador y lógica del nivel
// Crea el jugador en el SpawnPoint y conecta Goal, KillZone, LevelManager, LevelHud y la cámara.
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class PlayerSetup
{
    private const string LevelRootName = "Nivel_Ruinas";
    private const string PlayerName = "Player";
    private const string PlayerTag = "Player";
    private const string PhysicsMaterialPath = PixelArtImporter.ArtFolder + "/SinFriccion.physicsMaterial2D";
    private const string PlayerSpritePath = PixelArtImporter.ArtFolder + "/Decor/silueta_personaje.png";
    private const int PlayerSortingOrder = 20;

    [MenuItem("Tools/Pixel Art/Crear jugador y lógica del nivel")]
    public static void Setup()
    {
        GameObject levelRoot = GameObject.Find(LevelRootName);

        if (levelRoot == null)
        {
            Debug.LogError("[Jugador] Primero construye el nivel (Tools > Pixel Art > Construir nivel...).");
            return;
        }

        Transform spawnPoint = levelRoot.transform.Find("Logica/SpawnPoint");
        Transform goal = levelRoot.transform.Find("Logica/Goal");
        Transform killZone = levelRoot.transform.Find("Logica/KillZone");

        PlayerController2D player = CreatePlayer(spawnPoint);
        HideReferenceSilhouette(levelRoot.transform);
        ConnectLevelLogic(levelRoot, player, spawnPoint, goal, killZone);
        ConnectCamera(player.transform);

        EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
        Selection.activeGameObject = player.gameObject;
        Debug.Log("[Jugador] Listo. Play: A/D o flechas, Espacio para saltar, Shift para correr.");
    }

    private static PlayerController2D CreatePlayer(Transform spawnPoint)
    {
        GameObject oldPlayer = GameObject.Find(PlayerName);

        if (oldPlayer != null)
        {
            Undo.DestroyObjectImmediate(oldPlayer);
        }

        GameObject player = new GameObject(PlayerName);
        Undo.RegisterCreatedObjectUndo(player, "Crear jugador");
        player.tag = PlayerTag;
        player.transform.position = spawnPoint != null ? spawnPoint.position : new Vector3(4.5f, 3f, 0f);

        SpriteRenderer spriteRenderer = player.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(PlayerSpritePath);
        spriteRenderer.sortingOrder = PlayerSortingOrder;

        Rigidbody2D body = player.AddComponent<Rigidbody2D>();
        body.gravityScale = 3f;
        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.sharedMaterial = LoadOrCreateFrictionlessMaterial();

        // Unos 10x21 px de la silueta de 16x24; el pivote está en los pies.
        BoxCollider2D box = player.AddComponent<BoxCollider2D>();
        box.size = new Vector2(0.6f, 1.3f);
        box.offset = new Vector2(0f, 0.68f);
        box.edgeRadius = 0.02f;

        PlayerController2D controller = player.AddComponent<PlayerController2D>();
        player.AddComponent<PlayerHealth>();
        player.AddComponent<PlayerHurtFeedback>();
        return controller;
    }

    // Sin fricción, para que el jugador no se quede pegado a las paredes.
    private static PhysicsMaterial2D LoadOrCreateFrictionlessMaterial()
    {
        PhysicsMaterial2D material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(PhysicsMaterialPath);

        if (material == null)
        {
            material = new PhysicsMaterial2D("SinFriccion") { friction = 0f, bounciness = 0f };
            AssetDatabase.CreateAsset(material, PhysicsMaterialPath);
        }

        return material;
    }

    // La silueta de referencia del diseño ya no hace falta en juego.
    private static void HideReferenceSilhouette(Transform levelRoot)
    {
        Transform silhouette = levelRoot.Find("Decoracion/silueta_personaje");

        if (silhouette != null)
        {
            silhouette.gameObject.SetActive(false);
        }
    }

    private static void ConnectLevelLogic(
        GameObject levelRoot, PlayerController2D player, Transform spawnPoint, Transform goal, Transform killZone)
    {
        if (goal != null && !goal.TryGetComponent(out Goal _))
        {
            goal.gameObject.AddComponent<Goal>();
        }

        if (killZone != null && !killZone.TryGetComponent(out KillZone _))
        {
            killZone.gameObject.AddComponent<KillZone>();
        }

        if (!levelRoot.TryGetComponent(out LevelManager levelManager))
        {
            levelManager = levelRoot.AddComponent<LevelManager>();
        }

        if (!levelRoot.TryGetComponent(out LevelHud _))
        {
            levelRoot.AddComponent<LevelHud>();
        }

        SerializedFieldUtility.SetObject(levelManager, "_spawnPoint", spawnPoint);
        SerializedFieldUtility.SetObject(levelManager, "_player", player);
    }

    private static void ConnectCamera(Transform player)
    {
        Camera camera = Camera.main;

        if (camera == null)
        {
            return;
        }

        if (!camera.TryGetComponent(out CameraFollow2D follow))
        {
            follow = camera.gameObject.AddComponent<CameraFollow2D>();
        }

        SerializedFieldUtility.SetObject(follow, "_target", player);
    }
}
