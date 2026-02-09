using UnityEngine;
using System.Collections.Generic;
using CityGenerator.Data;
using CityGenerator.Config;

namespace CityGenerator.Buildings
{
    /// <summary>
    /// Handles building placement on building lots
    /// </summary>
    public class BuildingGenerator
    {
        private CityGeneratorConfig config;
        private System.Random random;
        
        public BuildingGenerator(CityGeneratorConfig config, System.Random random)
        {
            this.config = config;
            this.random = random;
        }
        
        /// <summary>
        /// Place buildings on available lots based on density setting
        /// </summary>
        public void GenerateBuildings(CityData cityData, Transform parent, List<GameObject> buildingPrefabs)
        {
            if (buildingPrefabs == null || buildingPrefabs.Count == 0)
            {
                Debug.LogWarning("No building prefabs assigned, skipping building placement");
                return;
            }
            
            int placedBuildings = 0;
            
            for (int x = 0; x < cityData.Width; x++)
            {
                for (int z = 0; z < cityData.Height; z++)
                {
                    GridCell cell = cityData.GetCell(x, z);
                    
                    if (cell == GridCell.BuildingLot)
                    {
                        // Use density to determine if a building should be placed
                        float roll = (float)random.NextDouble();
                        if (roll <= config.buildingDensity)
                        {
                            PlaceBuilding(cityData, x, z, parent, buildingPrefabs);
                            placedBuildings++;
                        }
                    }
                }
            }
            
            Debug.Log($"Buildings placed: {placedBuildings} buildings");
        }
        
        /// <summary>
        /// Place a single building at the specified grid position
        /// </summary>
        private void PlaceBuilding(CityData cityData, int x, int z, Transform parent, List<GameObject> buildingPrefabs)
        {
            // Select a random building prefab
            GameObject prefab = buildingPrefabs[random.Next(buildingPrefabs.Count)];
            
            Vector3 position = cityData.GridToWorld(x, z);
            
            // Determine rotation to face nearest road
            Quaternion rotation = DetermineBuildingRotation(cityData, x, z);
            
            GameObject building = Object.Instantiate(prefab, position, rotation, parent);
            building.name = $"Building_{x}_{z}";
        }
        
        /// <summary>
        /// Determine building rotation to face the nearest road
        /// </summary>
        private Quaternion DetermineBuildingRotation(CityData cityData, int x, int z)
        {
            // Check cardinal directions for roads
            bool roadNorth = z < cityData.Height - 1 && IsRoadCell(cityData.GetCell(x, z + 1));
            bool roadSouth = z > 0 && IsRoadCell(cityData.GetCell(x, z - 1));
            bool roadEast = x < cityData.Width - 1 && IsRoadCell(cityData.GetCell(x + 1, z));
            bool roadWest = x > 0 && IsRoadCell(cityData.GetCell(x - 1, z));
            
            // Face the nearest road (priority: South > North > West > East)
            if (roadSouth) return Quaternion.Euler(0, 0, 0);      // Face south
            if (roadNorth) return Quaternion.Euler(0, 180, 0);    // Face north
            if (roadWest) return Quaternion.Euler(0, 90, 0);      // Face west
            if (roadEast) return Quaternion.Euler(0, -90, 0);     // Face east
            
            // Default rotation if no adjacent road (shouldn't happen normally)
            return Quaternion.identity;
        }
        
        private bool IsRoadCell(GridCell cell)
        {
            return cell == GridCell.Road || cell == GridCell.Intersection;
        }
    }
}
