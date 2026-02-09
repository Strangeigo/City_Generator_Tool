using UnityEngine;

namespace CityGenerator.Config
{
    /// <summary>
    /// Configuration parameters for city generation
    /// </summary>
    [CreateAssetMenu(fileName = "CityGeneratorConfig", menuName = "City Generator/Config", order = 1)]
    public class CityGeneratorConfig : ScriptableObject
    {
    //               //
    // GRID SETTINGS //
    //               //

        [Header("Grid Settings")]
        [Tooltip("Width of the city in grid cells")]
        [Range(5, 100)]
        public int cityWidth = 20;
        
        [Tooltip("Height of the city in grid cells")]
        [Range(5, 100)]
        public int cityHeight = 20;
        
        [Tooltip("Size of each grid cell in world units")]
        [Range(1f, 10f)]
        public float cellSize = 2f;
        
    //                       //
    // ROAD & BLOCK SETTINGS //
    //                       //
        [Header("Block Settings")]
        [Tooltip("Number of cells between roads (block size)")]
        [Range(2, 20)]
        public int blockSize = 5;
        
        [Tooltip("Width of roads in cells")]
        [Range(1, 3)]
        public int roadWidth = 1;
        
    //                        //
    // BUILDING & PROP SETTINGS //
    //                        //
        [Header("Building Settings")]
        [Tooltip("Percentage of available lots that should have buildings (0-1)")]
        [Range(0f, 1f)]
        public float buildingDensity = 0.7f;
        
        [Tooltip("Minimum building spacing from roads")]
        [Range(0, 2)]
        public int buildingSetback = 0;
        

    //                        //
    // ADVANCED SETTINGS     //
    //                        //
        [Header("Advanced Settings")]
        [Tooltip("Seed for random generation (0 for random seed)")]
        public int randomSeed = 0;
        
        [Tooltip("Enable debug visualization in Scene view")]
        public bool showDebugGizmos = true;
        
        /// <summary>
        /// Validate configuration values
        /// </summary>
        private void OnValidate()
        {
            // Ensure city is large enough to have at least one block
            int minSize = blockSize + roadWidth + 2;
            if (cityWidth < minSize) cityWidth = minSize;
            if (cityHeight < minSize) cityHeight = minSize;
        }
    }
}
