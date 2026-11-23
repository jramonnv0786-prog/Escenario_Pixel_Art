// Assets/Editor/LevelBuilder.cs
// Menú: Tools > Pixel Art > Construir nivel Ruinas del Bosque
// Monta en la escena abierta: Grid + Tilemaps con colisión, fondos con parallax,
// decoración, SpawnPoint (A), Goal (B), KillZone y cámara pixel perfect 320x180.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class LevelBuilder
{
    const string Art = PixelArtImporter.ArtFolder;
    const string TilesetPath = Art + "/Tiles/tileset_16x16.png";

    // Fila superior primero. Letra = índice del tile (A=0). '.' = vacío. 60 x 11 celdas.
    static readonly string[] Map =
    {
        "............................................................",
        "............................................................",
        "............................................................",
        ".........................FGGH...............................",
        "......................................QS....................",
        ".....................FGH..............TU....................",
        "....................................ADJJBBCOOOO.............",
        "............AXBBDDXC............N..ALJJJLLK....AXC..........",
        "DDXBBDDXBC..IJLLJJJK..............ALJJJLLJK....IJLDDXBBDDXBB",
        "JJJLLJJJLK..ILLJJJLLDXBBDDXBBDC...IJJJLLJJK....ILLJJJLLJJJLL",
        "JJLLJJJLLK..ILJJJLLJJJLLJJJLLJK...IJJLLJJJK....ILJJJLLJJJLLJ",
    };
    // Plataformas flotantes y puente: van al Tilemap de una sola dirección
    static readonly HashSet<int> OneWay = new HashSet<int> { 5, 6, 7, 13, 14 };

    // (sprite, x, y) en unidades del mundo; pivote abajo-centro
    static readonly (string name, float x, float y)[] Decor =
    {
        ("arco_inicio", 2.0000f, 3.0000f),
        ("cartel", 6.5000f, 3.0000f),
        ("arbusto", 9.0000f, 3.0000f),
        ("arbusto", 15.0000f, 4.0000f),
        ("arbusto", 52.0000f, 3.0000f),
        ("arbusto", 28.0000f, 2.0000f),
        ("setas", 22.5000f, 2.0000f),
        ("setas", 29.5000f, 2.0000f),
        ("setas", 49.5000f, 4.0000f),
        ("setas", 58.5000f, 3.0000f),
        ("setas", 23.5000f, 6.0000f),
        ("columna_rota", 17.6250f, 4.0000f),
        ("columna_rota", 41.5000f, 5.0000f),
        ("farol", 12.5000f, 4.0000f),
        ("farol", 19.5000f, 4.0000f),
        ("farol", 36.5000f, 5.0000f),
        ("farol", 48.5000f, 4.0000f),
        ("farol", 55.5000f, 3.0000f),
        ("hierba_b", 0.5000f, 3.0000f),
        ("hierba_b", 1.5000f, 3.0000f),
        ("hierba_a", 3.5000f, 3.0000f),
        ("hierba_a", 5.5000f, 3.0000f),
        ("hierba_b", 13.5000f, 4.0000f),
        ("hierba_b", 18.5000f, 4.0000f),
        ("hierba_a", 20.5000f, 2.0000f),
        ("hierba_b", 27.5000f, 2.0000f),
        ("hierba_b", 28.5000f, 2.0000f),
        ("hierba_a", 30.5000f, 2.0000f),
        ("hierba_b", 34.5000f, 3.0000f),
        ("hierba_b", 35.5000f, 4.0000f),
        ("hierba_b", 36.5000f, 5.0000f),
        ("hierba_a", 37.5000f, 5.0000f),
        ("hierba_b", 52.5000f, 3.0000f),
        ("hierba_b", 57.5000f, 3.0000f),
        ("hierba_a", 59.5000f, 3.0000f),
        ("santuario_cristal", 27.0000f, 8.0000f),
        ("bandera_meta", 57.5000f, 3.0000f),
        ("silueta_personaje", 4.5000f, 3.0000f),
    };

    [MenuItem("Tools/Pixel Art/Construir nivel Ruinas del Bosque")]
    public static void Build()
    {
        PixelArtImporter.ReapplyAll();
        var sprites = LoadTileSprites();
        if (sprites.Count < 24) { PixelArtImporter.Slice(TilesetPath); sprites = LoadTileSprites(); }
        if (sprites.Count < 24) { Debug.LogError($"[Nivel] No encuentro los 24 tiles en {TilesetPath}"); return; }
        var tiles = MakeTiles(sprites);

        var old = GameObject.Find("Nivel_Ruinas");
        if (old) Undo.DestroyObjectImmediate(old);
        var root = new GameObject("Nivel_Ruinas");
        Undo.RegisterCreatedObjectUndo(root, "Construir nivel");

        // --- Terreno jugable ---
        var grid = new GameObject("Grid", typeof(Grid));
        grid.transform.SetParent(root.transform);
        var suelo = MakeTilemap(grid.transform, "Tilemap_Suelo", false);
        var plat = MakeTilemap(grid.transform, "Tilemap_Plataformas", true);
        for (int i = 0; i < Map.Length; i++)
        {
            int row = Map.Length - 1 - i;
            for (int c = 0; c < Map[i].Length; c++)
            {
                char ch = Map[i][c];
                if (ch == '.') continue;
                int idx = ch - 'A';
                (OneWay.Contains(idx) ? plat : suelo).SetTile(new Vector3Int(c, row, 0), tiles[idx]);
            }
        }

        // --- Fondos con parallax ---
        var fondos = Child(root.transform, "Fondos");
        MakeBackground(fondos, "Cielo", -30, 0.95f);
        MakeBackground(fondos, "Montanas", -20, 0.8f);
        MakeBackground(fondos, "Bosque", -10, 0.5f);

        // --- Decoración ---
        var deco = Child(root.transform, "Decoracion");
        foreach (var d in Decor)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>($"{Art}/Decor/{d.name}.png");
            if (!sp) { Debug.LogWarning($"[Nivel] Falta el sprite {d.name}"); continue; }
            var go = new GameObject(d.name, typeof(SpriteRenderer));
            go.transform.SetParent(deco);
            go.transform.position = new Vector3(d.x, d.y, 0f);
            var sr = go.GetComponent<SpriteRenderer>();
            sr.sprite = sp;
            sr.sortingOrder = d.name == "silueta_personaje" ? 10 : 5;
        }

        // --- Lógica del recorrido ---
        var logica = Child(root.transform, "Logica");
        var spawn = Child(logica, "SpawnPoint");
        spawn.position = new Vector3(4.5f, 3f, 0f);
        var goal = Child(logica, "Goal");
        goal.position = new Vector3(57.5f, 5.5f, 0f);
        var gc = goal.gameObject.AddComponent<BoxCollider2D>(); gc.isTrigger = true; gc.size = new Vector2(1f, 5f);
        var kill = Child(logica, "KillZone");
        kill.position = new Vector3(30f, -2f, 0f);
        var kc = kill.gameObject.AddComponent<BoxCollider2D>(); kc.isTrigger = true; kc.size = new Vector2(80f, 1f);

        SetupCamera();
        EditorSceneManager.MarkSceneDirty(root.scene);
        Selection.activeGameObject = root;
        Debug.Log("[Nivel] Ruinas del Bosque construido. Pulsa Play y mueve la cámara en X para ver el parallax.");
    }

    static List<Sprite> LoadTileSprites() =>
        AssetDatabase.LoadAllAssetsAtPath(TilesetPath).OfType<Sprite>()
            .Where(s => int.TryParse(s.name.Substring(s.name.LastIndexOf('_') + 1), out _))
            .OrderBy(s => int.Parse(s.name.Substring(s.name.LastIndexOf('_') + 1))).ToList();

    static Tile[] MakeTiles(List<Sprite> sprites)
    {
        string dir = Art + "/Tiles/TileAssets";
        if (!AssetDatabase.IsValidFolder(dir)) AssetDatabase.CreateFolder(Art + "/Tiles", "TileAssets");
        var result = new Tile[sprites.Count];
        for (int i = 0; i < sprites.Count; i++)
        {
            string path = $"{dir}/tile_{i:00}.asset";
            var t = AssetDatabase.LoadAssetAtPath<Tile>(path);
            if (!t) { t = ScriptableObject.CreateInstance<Tile>(); AssetDatabase.CreateAsset(t, path); }
            t.sprite = sprites[i];
            t.colliderType = Tile.ColliderType.Sprite; // el puente solo colisiona en sus tablas
            EditorUtility.SetDirty(t);
            result[i] = t;
        }
        AssetDatabase.SaveAssets();
        return result;
    }

    static Tilemap MakeTilemap(Transform parent, string name, bool oneWay)
    {
        var go = new GameObject(name, typeof(Tilemap), typeof(TilemapRenderer));
        go.transform.SetParent(parent, false);
        var rb = go.AddComponent<Rigidbody2D>(); rb.bodyType = RigidbodyType2D.Static;
        var tc = go.AddComponent<TilemapCollider2D>();
        var comp = go.AddComponent<CompositeCollider2D>();
        tc.compositeOperation = Collider2D.CompositeOperation.Merge;
        if (oneWay)
        {
            var eff = go.AddComponent<PlatformEffector2D>();
            eff.useOneWay = true; eff.surfaceArc = 170f;
            comp.usedByEffector = true;
        }
        return go.GetComponent<Tilemap>();
    }

    static void MakeBackground(Transform parent, string name, int order, float factor)
    {
        var sp = AssetDatabase.LoadAssetAtPath<Sprite>($"{Art}/Fondos/{name}.png");
        if (!sp) { Debug.LogWarning($"[Nivel] Falta el fondo {name}"); return; }
        var go = new GameObject(name, typeof(SpriteRenderer));
        go.transform.SetParent(parent);
        go.transform.position = new Vector3(sp.bounds.size.x / 2f, sp.bounds.size.y / 2f, 0f);
        var sr = go.GetComponent<SpriteRenderer>();
        sr.sprite = sp;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = new Vector2(sp.bounds.size.x * 3f, sp.bounds.size.y);
        sr.sortingOrder = order;
        SerializedFieldUtility.SetFloat(go.AddComponent<ParallaxLayer>(), "_factor", factor);
    }

    static void SetupCamera()
    {
        var cam = Camera.main;
        if (!cam) { Debug.LogWarning("[Nivel] No hay Main Camera en la escena."); return; }
        cam.orthographic = true;
        cam.orthographicSize = 180f / 2f / PixelArtImporter.PPU; // 5.625 -> 11.25 tiles de alto
        cam.transform.position = new Vector3(10f, 5.625f, -10f);
        cam.backgroundColor = new Color32(0x1e, 0x18, 0x38, 0xff);

        // Pixel Perfect Camera de URP (se busca por nombre para no depender del ensamblado)
        var type = TypeCache.GetTypesDerivedFrom<Component>()
            .FirstOrDefault(t => t.Name == "PixelPerfectCamera" && (t.Namespace ?? "").Contains("Universal"));
        if (type == null) { Debug.LogWarning("[Nivel] Añade a mano la Pixel Perfect Camera (PPU 16, 320x180)."); return; }
        var ppc = cam.GetComponent(type) ?? Undo.AddComponent(cam.gameObject, type);
        void Set(string prop, object v) { var p = type.GetProperty(prop); if (p != null && p.CanWrite) p.SetValue(ppc, v); }
        Set("assetsPPU", PixelArtImporter.PPU);
        Set("refResolutionX", 320);
        Set("refResolutionY", 180);
    }

    static Transform Child(Transform parent, string name)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        return t;
    }
}
