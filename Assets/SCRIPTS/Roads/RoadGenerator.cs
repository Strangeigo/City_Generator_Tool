using UnityEngine;
using CityGenerator.Data;
using CityGenerator.Config;

namespace CityGenerator.Roads
{
    /// <summary>
    /// Handles road placement and grid marking
    /// </summary>
    public class RoadGenerator
    {
        private CityGeneratorConfig config;
        
        public RoadGenerator(CityGeneratorConfig config)
        {
            this.config = config;
        }
        
        /// <summary>
        /// Generate roads on the grid at regular intervals
        /// </summary>
        public void GenerateRoads(CityData cityData)
        {
            int totalRoads = 0;
            int totalIntersections = 0;
            
            // Place horizontal roads
            for (int z = 0; z < cityData.Height; z += config.blockSize + config.roadWidth)
            {
                for (int x = 0; x < cityData.Width; x++)
                {
                    for (int roadOffset = 0; roadOffset < config.roadWidth; roadOffset++)
                    {
                        int roadZ = z + roadOffset;
                        if (cityData.IsValidPosition(x, roadZ))
                        {
                            cityData.SetCell(x, roadZ, GridCell.Road);
                            totalRoads++;
                        }
                    }
                }
            }
            
            // Place vertical roads
            for (int x = 0; x < cityData.Width; x += config.blockSize + config.roadWidth)
            {
                for (int z = 0; z < cityData.Height; z++)
                {
                    for (int roadOffset = 0; roadOffset < config.roadWidth; roadOffset++)
                    {
                        int roadX = x + roadOffset;
                        if (cityData.IsValidPosition(roadX, z))
                        {
                            // Mark as road (will be intersection check next)
                            cityData.SetCell(roadX, z, GridCell.Road);
                        }
                    }
                }
            }
            
            // Mark intersections (where horizontal and vertical roads meet)
            for (int x = 0; x < cityData.Width; x += config.blockSize + config.roadWidth)
            {
                for (int z = 0; z < cityData.Height; z += config.blockSize + config.roadWidth)
                {
                    for (int xOffset = 0; xOffset < config.roadWidth; xOffset++)
                    {
                        for (int zOffset = 0; zOffset < config.roadWidth; zOffset++)
                        {
                            int roadX = x + xOffset;
                            int roadZ = z + zOffset;
                            
                            if (cityData.IsValidPosition(roadX, roadZ))
                            {
                                cityData.SetCell(roadX, roadZ, GridCell.Intersection);
                                totalIntersections++;
                            }
                        }
                    }
                }
            }
            
            Debug.Log($"Roads generated: {totalRoads} road cells, {totalIntersections} intersection cells");
        }
        
        /// <summary>
        /// Instantiate road prefabs at road cell positions
        /// </summary>
        public void PlaceRoadPrefabs(CityData cityData, Transform parent, GameObject roadPrefab, GameObject intersectionPrefab)
        {
            if (roadPrefab == null)
            {
                Debug.LogWarning("Road prefab not assigned, skipping road placement");
                return;
            }
            
            int placedRoads = 0;
            int placedIntersections = 0;
            
            for (int x = 0; x < cityData.Width; x++)
            {
                for (int z = 0; z < cityData.Height; z++)
                {
                    GridCell cell = cityData.GetCell(x, z);
                    Vector3 position = cityData.GridToWorld(x, z);
                    
                    if (cell == GridCell.Intersection && intersectionPrefab != null)
                    {
                        GameObject intersection = Object.Instantiate(intersectionPrefab, position, Quaternion.identity, parent);
                        intersection.name = $"Intersection_{x}_{z}";
                        placedIntersections++;
                    }
                    else if (cell == GridCell.Road)
                    {
                        // Determine rotation based on neighboring roads
                        Quaternion rotation = DetermineRoadRotation(cityData, x, z);
                        GameObject road = Object.Instantiate(roadPrefab, position, rotation, parent);
                        road.name = $"Road_{x}_{z}";
                        placedRoads++;
                    }
                }
            }
            
            Debug.Log($"Roads placed: {placedRoads} road segments, {placedIntersections} intersections");
        }
        
        /// <summary>
        /// Determine the rotation for a road segment based on its orientation
        /// </summary>
        private Quaternion DetermineRoadRotation(CityData cityData, int x, int z)
        {
            // Check vertical neighbors
            bool hasNorth = z < cityData.Height - 1 && IsRoadCell(cityData.GetCell(x, z + 1));
            bool hasSouth = z > 0 && IsRoadCell(cityData.GetCell(x, z - 1));
            
            // If road extends north-south, rotate 90 degrees
            if (hasNorth || hasSouth)
            {
                return Quaternion.Euler(0, 90, 0);
            }
            
            // Default: horizontal road (east-west)
            return Quaternion.identity;
        }
        
        private bool IsRoadCell(GridCell cell)
        {
            return cell == GridCell.Road || cell == GridCell.Intersection;
        }
    }
}
