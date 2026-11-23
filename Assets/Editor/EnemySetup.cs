// Menú: Tools > Pixel Art > Crear y colocar enemigos
// Crea el prefab EnemyBeetle y coloca enemigos en superficies que cumplen las medidas
// de diseño de niveles (reglas de Blasphemous a nuestra escala, 1 tile = 32 unidades):
// 8 tiles para un enemigo pequeño y 9 para dos.
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class EnemySetup
{
    private const string LevelRootName = "Nivel_Ruinas";
    private const string ContainerName = "Enemies";
    private const string SpriteFolder = PixelArtImporter.ArtFolder + "/Enemies";
    private const string PrefabFolder = "Assets/Prefabs/Enemies";
    private const string PrefabPath = PrefabFolder + "/EnemyBeetle.prefab";
    private const string PhysicsMaterialPath = PixelArtImporter.ArtFolder + "/SinFriccion.physicsMaterial2D";
    private const int EnemySortingOrder = 15;

    // Posición de los pies del enemigo y sentido inicial.
    // x 20-30 (11 tiles, y = 2): primer enemigo, en la zona baja y amplia.
    // x 50-59 (10 tiles, y = 3): dos enemigos antes de la meta, como desafío final.
    private static readonly (Vector2 position, bool startsMovingRight)[] Placements =
    {
        (new Vector2(25.5f, 2f), false),
        (new Vector2(52.5f, 3f), true),
        (new Vector2(56.5f, 3f), false),
    };

    [MenuItem("Tools/Pixel Art/Crear y colocar enemigos")]
    public static void Setup()
    {
        GameObject levelRoot = GameObject.Find(LevelRootName);

        if (levelRoot == null)
        {
            Debug.LogError("[Enemigos] Primero construye el nivel (Tools > Pixel Art > Construir nivel...).");
            return;
        }

        // Asegura que los sprites nuevos se importan como pixel art (PPU 16, Point, pivote abajo).
        PixelArtImporter.ReapplyAll();

        GameObject prefab = CreatePrefab();

        if (prefab == null)
        {
            return;
        }

        PlaceEnemies(levelRoot.transform, prefab);
        EditorSceneManager.MarkSceneDirty(levelRoot.scene);
        Debug.Log($"[Enemigos] Prefab en {PrefabPath} y {Placements.Length} enemigos colocados. Pulsa Play.");
    }

    private static GameObject CreatePrefab()
    {
        Sprite walk01 = LoadSprite("spr_enemy_beetle_walk_01");
        Sprite walk02 = LoadSprite("spr_enemy_beetle_walk_02");
        Sprite squashed = LoadSprite("spr_enemy_beetle_squashed");

        if (walk01 == null || walk02 == null || squashed == null)
        {
            Debug.LogError($"[Enemigos] Faltan los sprites del enemigo en {SpriteFolder}.");
            return null;
        }

        EnsureFolder("Assets", "Prefabs");
        EnsureFolder("Assets/Prefabs", "Enemies");

        GameObject enemy = new GameObject("EnemyBeetle");

        try
        {
            SpriteRenderer spriteRenderer = enemy.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = walk01;
            spriteRenderer.sortingOrder = EnemySortingOrder;

            Rigidbody2D body = enemy.AddComponent<Rigidbody2D>();
            body.gravityScale = 3f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(PhysicsMaterialPath);

            // El caparazón mide unos 13x10 px; el pivote está en los pies.
            BoxCollider2D box = enemy.AddComponent<BoxCollider2D>();
            box.size = new Vector2(0.8f, 0.6f);
            box.offset = new Vector2(0f, 0.3f);

            SpriteFlipbook flipbook = enemy.AddComponent<SpriteFlipbook>();
            SetFrames(flipbook, walk01, walk02);

            enemy.AddComponent<EnemyPatrol>();

            EnemyStomp stomp = enemy.AddComponent<EnemyStomp>();
            SetObjectField(stomp, "_squashedSprite", squashed);

            return PrefabUtility.SaveAsPrefabAsset(enemy, PrefabPath);
        }
        finally
        {
            Object.DestroyImmediate(enemy);
        }
    }

    private static void PlaceEnemies(Transform levelRoot, GameObject prefab)
    {
        Transform oldContainer = levelRoot.Find(ContainerName);

        if (oldContainer != null)
        {
            Undo.DestroyObjectImmediate(oldContainer.gameObject);
        }

        GameObject container = new GameObject(ContainerName);
        Undo.RegisterCreatedObjectUndo(container, "Colocar enemigos");
        container.transform.SetParent(levelRoot, false);

        for (int i = 0; i < Placements.Length; i++)
        {
            GameObject enemy = (GameObject)PrefabUtility.InstantiatePrefab(prefab, container.transform);
            enemy.name = $"EnemyBeetle_{i + 1:00}";
            enemy.transform.position = Placements[i].position;

            SerializedObject patrol = new SerializedObject(enemy.GetComponent<EnemyPatrol>());
            patrol.FindProperty("_startsMovingRight").boolValue = Placements[i].startsMovingRight;
            patrol.ApplyModifiedPropertiesWithoutUndo();
        }

        Selection.activeGameObject = container;
    }

    private static Sprite LoadSprite(string fileName)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>($"{SpriteFolder}/{fileName}.png");
    }

    private static void SetFrames(SpriteFlipbook flipbook, params Sprite[] frames)
    {
        SerializedObject serialized = new SerializedObject(flipbook);
        SerializedProperty framesProperty = serialized.FindProperty("_frames");
        framesProperty.arraySize = frames.Length;

        for (int i = 0; i < frames.Length; i++)
        {
            framesProperty.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetObjectField(Object target, string fieldName, Object value)
    {
        SerializedObject serialized = new SerializedObject(target);
        serialized.FindProperty(fieldName).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void EnsureFolder(string parent, string folderName)
    {
        if (!AssetDatabase.IsValidFolder($"{parent}/{folderName}"))
        {
            AssetDatabase.CreateFolder(parent, folderName);
        }
    }
}
