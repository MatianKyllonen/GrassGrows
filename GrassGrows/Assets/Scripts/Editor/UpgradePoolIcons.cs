
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class UpgradePoolIcons
{
    static UpgradePoolIcons()
    {
        EditorApplication.projectWindowItemOnGUI += DrawUpgradeIcon;
        EditorApplication.hierarchyChanged += RepaintProject;
        EditorApplication.projectChanged += RepaintProject;
    }

    private static void RepaintProject()
    {
        EditorApplication.RepaintProjectWindow();
    }

    private static void DrawUpgradeIcon(string guid, Rect rect)
    {
        string path = AssetDatabase.GUIDToAssetPath(guid);

        Upgrade upgrade = AssetDatabase.LoadAssetAtPath<Upgrade>(path);

        if (!upgrade)
            return;

        bool inPool = false;
        bool inTesting = false;

        PlayerProgression[] progressions =
            Resources.FindObjectsOfTypeAll<PlayerProgression>();

        foreach (var progression in progressions)
        {
            if (!progression)
                continue;

            // Ignore prefab assets and objects outside loaded scenes.
            if (!progression.gameObject.scene.IsValid())
                continue;

            if (progression.upgradePool != null &&
                System.Array.Exists(progression.upgradePool, u => u == upgrade))
            {
                inPool = true;
            }

            if (progression.testingUpgrades != null &&
                System.Array.Exists(progression.testingUpgrades, u => u == upgrade))
            {
                inTesting = true;
            }
        }

        if (!inPool && !inTesting)
            return;

        float size = 16f;

        Rect badge = new Rect(
            rect.xMax - size - 2f,
            rect.y + 1f,
            size,
            size
        );

        Color color = inPool && inTesting
            ? new Color(0.65f, 0.35f, 0.9f)
            : inTesting
                ? new Color(0.2f, 0.55f, 1f)
                : new Color(0.2f, 0.75f, 0.35f);

        EditorGUI.DrawRect(badge, color);

        GUIStyle style = new GUIStyle(EditorStyles.boldLabel)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 10,
            normal = { textColor = Color.white }
        };

        GUI.Label(
            badge,
            inPool && inTesting ? "B" : inTesting ? "T" : "P",
            style
        );
    }
}
