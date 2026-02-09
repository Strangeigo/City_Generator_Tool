using UnityEngine;
using UnityEditor;

/// <summary>
/// Utility to create placeholder prefabs for testing the city generator
/// </summary>
public class PlaceholderPrefabCreator : EditorWindow
{
    [MenuItem("City Generator/Create Placeholder Prefabs")]
    public static void CreatePlaceholders()
    {
        // Create Roads folder if it doesn't exist
        if (!AssetDatabase.IsValidFolder("Assets/PREFABS"))
            AssetDatabase.CreateFolder("Assets", "PREFABS");
        if (!AssetDatabase.IsValidFolder("Assets/PREFABS/Roads"))
            AssetDatabase.CreateFolder("Assets/PREFABS", "Roads");
        if (!AssetDatabase.IsValidFolder("Assets/PREFABS/Buildings"))
            AssetDatabase.CreateFolder("Assets/PREFABS", "Buildings");
        if (!AssetDatabase.IsValidFolder("Assets/PREFABS/Props"))
            AssetDatabase.CreateFolder("Assets/PREFABS", "Props");
        
        // Create Road prefab
        CreateRoadPrefab();
        
        // Create Intersection prefab
        CreateIntersectionPrefab();
        
        // Create Building prefabs
        CreateBuildingPrefabs();
        
        // Create Prop prefab
        CreatePropPrefab();
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log("Placeholder prefabs created successfully!");
        EditorUtility.DisplayDialog("Success", 
            "Placeholder prefabs created in Assets/PREFABS/\n\n" +
            "These simple colored cubes can be replaced with your Polycity assets later.", 
            "OK");
    }
    
    private static void CreateRoadPrefab()
    {
        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = "Road_Placeholder";
        road.transform.localScale = new Vector3(1.8f, 0.1f, 1.8f);
        road.GetComponent<Renderer>().material.color = new Color(0.3f, 0.3f, 0.3f);
        
        PrefabUtility.SaveAsPrefabAsset(road, "Assets/PREFABS/Roads/Road_Placeholder.prefab");
        DestroyImmediate(road);
    }
    
    private static void CreateIntersectionPrefab()
    {
        GameObject intersection = GameObject.CreatePrimitive(PrimitiveType.Cube);
        intersection.name = "Intersection_Placeholder";
        intersection.transform.localScale = new Vector3(1.8f, 0.1f, 1.8f);
        intersection.GetComponent<Renderer>().material.color = new Color(0.2f, 0.2f, 0.2f);
        
        PrefabUtility.SaveAsPrefabAsset(intersection, "Assets/PREFABS/Roads/Intersection_Placeholder.prefab");
        DestroyImmediate(intersection);
    }
    
    private static void CreateBuildingPrefabs()
    {
        // Create 3 different building types
        CreateBuildingPrefab("Building_Small", new Vector3(1.5f, 2f, 1.5f), new Color(0.8f, 0.6f, 0.4f));
        CreateBuildingPrefab("Building_Medium", new Vector3(1.5f, 3f, 1.5f), new Color(0.6f, 0.7f, 0.8f));
        CreateBuildingPrefab("Building_Tall", new Vector3(1.5f, 5f, 1.5f), new Color(0.7f, 0.5f, 0.6f));
    }
    
    private static void CreateBuildingPrefab(string name, Vector3 scale, Color color)
    {
        GameObject building = GameObject.CreatePrimitive(PrimitiveType.Cube);
        building.name = name + "_Placeholder";
        building.transform.localScale = scale;
        building.transform.position = new Vector3(0, scale.y / 2, 0); // Align bottom to ground
        building.GetComponent<Renderer>().material.color = color;
        
        PrefabUtility.SaveAsPrefabAsset(building, $"Assets/PREFABS/Buildings/{name}_Placeholder.prefab");
        DestroyImmediate(building);
    }
    
    private static void CreatePropPrefab()
    {
        GameObject prop = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        prop.name = "Prop_Tree_Placeholder";
        prop.transform.localScale = new Vector3(0.8f, 1.2f, 0.8f);
        prop.transform.position = new Vector3(0, 0.6f, 0);
        prop.GetComponent<Renderer>().material.color = new Color(0.2f, 0.7f, 0.2f);
        
        PrefabUtility.SaveAsPrefabAsset(prop, "Assets/PREFABS/Props/Prop_Tree_Placeholder.prefab");
        DestroyImmediate(prop);
    }
}
