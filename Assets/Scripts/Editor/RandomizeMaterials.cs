using UnityEngine;
using UnityEditor;

public class RandomizeMaterials : EditorWindow
{
    [MenuItem("Tools/Material Randomizer")]
    public static void ShowWindow()
    {
        GetWindow<RandomizeMaterials>("Material Randomizer");
    }

    private void OnGUI()
    {
        if (GUILayout.Button("Randomize House Materials", GUILayout.Height(40)))
        {
            RandomizeSelectedFolder();
        }
    }

    private void RandomizeSelectedFolder()
    {
        // Get the currently selected folder path in the Project window
        string houseMaterialPath = "Assets/Models/House/Materials";

        // Find all material assets within that folder
        string[] guids = AssetDatabase.FindAssets("t:Material", new[] { houseMaterialPath });

        if (guids.Length == 0)
        {
            Debug.LogWarning($"[Material Randomizer] No materials found in path: {houseMaterialPath}");
            return;
        }

        int modifiedCount = 0;

        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(assetPath);

            if (mat != null)
            {
                // Register the undo state so changes can be reverted via Ctrl+Z
                Undo.RecordObject(mat, "Randomize Material Color and Metallic");

                // Generate a fully saturated, full-brightness color (S=1, V=1)
                float randomHue = Random.Range(0.5f, 0.8f);
                Color randomColor = Color.HSVToRGB(randomHue, 0.4f, 1f);

                // Check for URP/HDRP property name, fallback to Built-in Standard if needed
                if (mat.HasProperty("_BaseColor"))
                {
                    mat.SetColor("_BaseColor", randomColor);
                }
                else if (mat.HasProperty("_MainTex")) // Standard shader fallback
                {
                    mat.SetColor("_Color", randomColor);
                }

                // Force metallic to 0
                if (mat.HasProperty("_Metallic"))
                {
                    mat.SetFloat("_Metallic", 0f);
                }

                // Tell Unity the asset has changed so it saves to disk
                EditorUtility.SetDirty(mat);
                modifiedCount++;
            }
        }

        // Save modifications to the asset database
        AssetDatabase.SaveAssets();
        Debug.Log($"[Material Randomizer] Successfully updated {modifiedCount} materials in '{houseMaterialPath}'.");
    }
}