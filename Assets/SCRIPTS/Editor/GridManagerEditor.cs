using UnityEngine;
using UnityEditor;

/// <summary>
/// Custom editor for GRID_MANAGER with generation buttons
/// </summary>
[CustomEditor(typeof(GRID_MANAGER))]
public class GridManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // Draw default inspector
        DrawDefaultInspector();
        
        GRID_MANAGER gridManager = (GRID_MANAGER)target;
        
        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("City Generation", EditorStyles.boldLabel);
        
        // Generate City button
        GUI.backgroundColor = Color.green;
        if (GUILayout.Button("Generate City", GUILayout.Height(40)))
        {
            if (EditorUtility.DisplayDialog(
                "Generate City",
                "This will clear any existing city and generate a new one. Continue?",
                "Generate", "Cancel"))
            {
                gridManager.GenerateCity();
            }
        }
        
        // Clear City button
        GUI.backgroundColor = Color.red;
        if (GUILayout.Button("Clear City", GUILayout.Height(30)))
        {
            if (EditorUtility.DisplayDialog(
                "Clear City",
                "This will remove all generated city objects. Continue?",
                "Clear", "Cancel"))
            {
                gridManager.ClearCity();
            }
        }
        
        GUI.backgroundColor = Color.white;
        
        // Info section
        EditorGUILayout.Space(10);
        EditorGUILayout.HelpBox(
            "1. Create a CityGeneratorConfig asset (Right-click > Create > City Generator > Config)\n" +
            "2. Assign the config to this component\n" +
            "3. Assign prefabs for roads, buildings, and props\n" +
            "4. Click 'Generate City' to create your procedural city!",
            MessageType.Info);
    }
}
