using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class SpriteAutoImporter : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        // Only apply to newly imported assets (prevents overwriting manual tweaks later)
        if (!assetImporter.importSettingsMissing) return;

        // Optional: Filter by specific folder path
        if (assetPath.Contains("Assets/Sprites"))
        {
            TextureImporter importer = (TextureImporter)assetImporter;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 16;
            importer.filterMode = FilterMode.Point; // Great for pixel art
            importer.textureCompression = TextureImporterCompression.Uncompressed;

            // Set Pivot to Bottom Center using TextureImporterSettings
            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            settings.spritePivot = new Vector2(0.5f, 0f);
            importer.SetTextureSettings(settings);
        }
    }
}
