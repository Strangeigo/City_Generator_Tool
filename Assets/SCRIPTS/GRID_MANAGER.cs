using UnityEngine;
using System.Collections.Generic;
using CityGenerator.Config;
using CityGenerator.Data;
using CityGenerator.Grid;
using CityGenerator.Roads;
using CityGenerator.Blocks;
using CityGenerator.Buildings;
using CityGenerator.Props;

/// <summary>
/// Main orchestrator for the city generation system
/// </summary>
public class GRID_MANAGER : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private CityGeneratorConfig config;
    
    [Header("Prefabs")]
    [SerializeField] private GameObject roadPrefab;
    [SerializeField] private GameObject intersectionPrefab;
    [SerializeField] private List<GameObject> buildingPrefabs = new List<GameObject>();
    [SerializeField] private GameObject propPrefab;
    
    [Header("Debug")]
    [SerializeField] private bool autoGenerateOnStart = false;
    
    // Internal state
    private CityData cityData;
    private GridGenerator gridGenerator;
    private RoadGenerator roadGenerator;
    private BlockGenerator blockGenerator;
    private BuildingGenerator buildingGenerator;
    private PropGenerator propGenerator;
    
    // Parent transforms for organization
    private Transform roadsParent;
    private Transform buildingsParent;
    private Transform propsParent;
    
    private System.Random random;
    
    void Start()
    {
        if (autoGenerateOnStart)
        {
            GenerateCity();
        }
    }
    
    /// <summary>
    /// Generate a complete city based on the current configuration
    /// </summary>
    public void GenerateCity()
    {
        if (config == null)
        {
            Debug.LogError("CityGeneratorConfig is not assigned! Please assign a config asset.");
            return;
        }
        
        // Clear any existing city
        ClearCity();
        
        // Initialize random seed
        int seed = config.randomSeed == 0 ? System.Environment.TickCount : config.randomSeed;
        random = new System.Random(seed);
        Debug.Log($"Generating city with seed: {seed}");
        
        // Create parent objects for organization
        CreateParentObjects();
        
        // Initialize generators
        gridGenerator = new GridGenerator(config);
        roadGenerator = new RoadGenerator(config);
        blockGenerator = new BlockGenerator(config);
        buildingGenerator = new BuildingGenerator(config, random);
        propGenerator = new PropGenerator(config, random);
        
        // Execute generation pipeline
        Debug.Log("=== Starting City Generation ===");
        
        // Step 1: Generate grid
        cityData = gridGenerator.GenerateGrid();
        
        // Step 2: Generate roads
        roadGenerator.GenerateRoads(cityData);
        
        // Step 3: Generate blocks
        blockGenerator.GenerateBlocks(cityData);
        
        // Step 4: Place road prefabs
        roadGenerator.PlaceRoadPrefabs(cityData, roadsParent, roadPrefab, intersectionPrefab);
        
        // Step 5: Place buildings
        buildingGenerator.GenerateBuildings(cityData, buildingsParent, buildingPrefabs);
        
        // Step 6: Place props
        propGenerator.GenerateProps(cityData, propsParent, propPrefab);
        
        Debug.Log("=== City Generation Complete ===");
    }
    
    /// <summary>
    /// Clear all generated city objects
    /// </summary>
    public void ClearCity()
    {
        DestroyParentObject("Roads");
        DestroyParentObject("Buildings");
        DestroyParentObject("Props");
        
        cityData = null;
        
        Debug.Log("City cleared");
    }
    
    /// <summary>
    /// Create parent transforms for organizational hierarchy
    /// </summary>
    private void CreateParentObjects()
    {
        roadsParent = new GameObject("Roads").transform;
        roadsParent.SetParent(transform);
        roadsParent.localPosition = Vector3.zero;
        
        buildingsParent = new GameObject("Buildings").transform;
        buildingsParent.SetParent(transform);
        buildingsParent.localPosition = Vector3.zero;
        
        propsParent = new GameObject("Props").transform;
        propsParent.SetParent(transform);
        propsParent.localPosition = Vector3.zero;
    }
    
    /// <summary>
    /// Destroy a child parent object by name
    /// </summary>
    private void DestroyParentObject(string objectName)
    {
        Transform child = transform.Find(objectName);
        if (child != null)
        {
            if (Application.isPlaying)
                Destroy(child.gameObject);
            else
                DestroyImmediate(child.gameObject);
        }
    }
    
    /// <summary>
    /// Draw debug gizmos in the Scene view
    /// </summary>
    private void OnDrawGizmos()
    {
        if (config != null && gridGenerator != null && cityData != null)
        {
            gridGenerator.DrawGizmos(cityData, transform.position);
        }
    }
}
