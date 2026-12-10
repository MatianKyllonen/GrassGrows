
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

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

        // Independently show a warning if the upgrade has no icon assigned.
        if (!upgrade.icon)
        {
            DrawMissingIconWarning(rect);
        }

        bool inPool = false;
        bool inTesting = false;
        int poolOccurrences = 0;

        PlayerProgression[] progressions =
            Resources.FindObjectsOfTypeAll<PlayerProgression>();

        foreach (var progression in progressions)
        {
            if (!progression)
                continue;

            // Ignore prefab assets and objects outside loaded scenes.
            if (!progression.gameObject.scene.IsValid())
                continue;

            if (progression.upgradePool != null)
            {
                foreach (var u in progression.upgradePool)
                {
                    if (u == upgrade)
                    {
                        inPool = true;
                        poolOccurrences++;
                    }
                }
            }

            if (progression.testingUpgrades != null &&
                System.Array.Exists(
                    progression.testingUpgrades,
                    u => u == upgrade))
            {
                inTesting = true;
            }
        }

        if (!inPool && !inTesting)
            return;

        bool duplicate = poolOccurrences > 1;

        float size = 18f;

        Rect badge = new Rect(
            rect.xMax - size - 2f,
            rect.y + 1f,
            size,
            size
        );

        Color color;
        string label;

        if (duplicate)
        {
            color = new Color(0.9f, 0.15f, 0.15f);
            label = poolOccurrences.ToString();
        }
        else
        {
            color = inPool && inTesting
                ? new Color(0.65f, 0.35f, 0.9f)
                : inTesting
                    ? new Color(0.2f, 0.55f, 1f)
                    : new Color(0.2f, 0.75f, 0.35f);

            label = inPool && inTesting
                ? "B"
                : inTesting ? "T" : "P";
        }

        EditorGUI.DrawRect(badge, color);

        GUIStyle style = new GUIStyle(EditorStyles.boldLabel)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 10,
            normal = { textColor = Color.white }
        };

        GUI.Label(badge, label, style);
    }

    private static void DrawMissingIconWarning(Rect rect)
    {
        float size = 18f;

        Rect warningRect = new Rect(
            rect.xMax - size - 2f,
            rect.yMax - size - 1f,
            size,
            size
        );

        GUIContent warningIcon =
            EditorGUIUtility.IconContent("console.warnicon.sml");

        warningIcon.tooltip = "This upgrade has no icon assigned!";

        GUI.Label(warningRect, warningIcon);
    }
}
