// Assets/Editor/PixelArtImporter.cs
// Todo PNG que entre en Assets/Art/PixelArt se importa como pixel art (PPU 16, Point, sin compresión).
//   /Tiles/  -> Multiple (se corta 16x16)      /Decor/ y /Enemies/ -> Single, pivote abajo-centro
//   /Fondos/ -> Repeat + Full Rect (para Draw Mode Tiled del parallax)
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

public class PixelArtImporter : AssetPostprocessor
{
    public const string ArtFolder = "Assets/Art/PixelArt";
    public const int PPU = 16;
    static bool s_Force;

    /// Vuelve a aplicar los ajustes a todo el arte (por si algún PNG entró antes que este script).
    [MenuItem("Tools/Pixel Art/Reaplicar ajustes a todo el arte")]
    public static void ReapplyAll()
    {
        s_Force = true;
        try
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { ArtFolder }))
                AssetDatabase.ImportAsset(AssetDatabase.GUIDToAssetPath(guid), ImportAssetOptions.ForceUpdate);
        }
        finally { s_Force = false; }
    }

    void OnPreprocessTexture()
    {
        var p = assetPath.Replace('\\', '/');
        if (!p.StartsWith(ArtFolder)) return;
        var ti = (TextureImporter)assetImporter;
        if (!ti.importSettingsMissing && !s_Force) return; // solo la primera vez: respeta tus cambios manuales

        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = p.Contains("/Tiles/") ? SpriteImportMode.Multiple : SpriteImportMode.Single;
        ti.spritePixelsPerUnit = PPU;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.wrapMode = p.Contains("/Fondos/") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;

        var s = new TextureImporterSettings();
        ti.ReadTextureSettings(s);
        if (p.Contains("/Decor/") || p.Contains("/Enemies/")) s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
        if (p.Contains("/Fondos/")) { s.spriteMeshType = SpriteMeshType.FullRect; s.spriteAlignment = (int)SpriteAlignment.Center; }
        ti.SetTextureSettings(s);
    }

    [MenuItem("Tools/Pixel Art/Cortar tileset seleccionado 16x16")]
    static void SliceSelected()
    {
        foreach (var obj in Selection.objects) Slice(AssetDatabase.GetAssetPath(obj));
    }

    /// Corta un PNG en celdas de 16x16 (de arriba-izquierda a abajo-derecha), ignorando celdas vacías.
    public static int Slice(string path)
    {
        if (!(AssetImporter.GetAtPath(path) is TextureImporter ti)) return 0;
        var tex = new Texture2D(2, 2);
        tex.LoadImage(File.ReadAllBytes(path));
        ti.spriteImportMode = SpriteImportMode.Multiple;

        var factory = new SpriteDataProviderFactories(); factory.Init();
        var dp = factory.GetSpriteEditorDataProviderFromObject(ti);
        dp.InitSpriteEditorDataProvider();

        var rects = new List<SpriteRect>();
        var ids = new List<SpriteNameFileIdPair>();
        string baseName = Path.GetFileNameWithoutExtension(path);
        int i = 0;
        for (int y = tex.height - PPU; y >= 0; y -= PPU)
            for (int x = 0; x + PPU <= tex.width; x += PPU)
            {
                if (IsEmpty(tex, x, y)) continue;
                var r = new SpriteRect
                {
                    name = $"{baseName}_{i++}",
                    rect = new Rect(x, y, PPU, PPU),
                    alignment = SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f),
                    spriteID = GUID.Generate()
                };
                rects.Add(r);
                ids.Add(new SpriteNameFileIdPair(r.name, r.spriteID));
            }
        dp.SetSpriteRects(rects.ToArray());
        dp.GetDataProvider<ISpriteNameFileIdDataProvider>()?.SetNameFileIdPairs(ids);
        dp.Apply();
        ti.SaveAndReimport();
        Debug.Log($"[PixelArt] {path}: {rects.Count} tiles cortados.");
        return rects.Count;
    }

    static bool IsEmpty(Texture2D t, int x0, int y0)
    {
        for (int y = y0; y < y0 + PPU; y++)
            for (int x = x0; x < x0 + PPU; x++)
                if (t.GetPixel(x, y).a > 0.01f) return false;
        return true;
    }
}
