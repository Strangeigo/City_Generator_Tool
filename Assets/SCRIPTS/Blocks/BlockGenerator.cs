using UnityEngine;
using System.Collections.Generic;
using CityGenerator.Data;
using CityGenerator.Config;

namespace CityGenerator.Blocks
{
    /// <summary>
    /// Identifies and manages city blocks (areas between roads)
    /// </summary>
    public class BlockGenerator
    {
        private CityGeneratorConfig config;
        
        public BlockGenerator(CityGeneratorConfig config)
        {
            this.config = config;
        }
        
        /// <summary>
        /// Identify blocks and mark building lots within them
        /// </summary>
        public void GenerateBlocks(CityData cityData)
        {
            int totalLots = 0;
            
            // Scan grid to find empty spaces (potential building lots)
            for (int x = 0; x < cityData.Width; x++)
            {
                for (int z = 0; z < cityData.Height; z++)
                {
                    GridCell cell = cityData.GetCell(x, z);
                    
                    // If cell is empty, it's a potential building lot
                    if (cell == GridCell.Empty)
                    {
                        // Apply setback if needed
                        if (config.buildingSetback > 0 && IsNearRoad(cityData, x, z, config.buildingSetback))
                        {
                            // Mark as prop space instead of building lot
                            cityData.SetCell(x, z, GridCell.PropSpace);
                        }
                        else
                        {
                            // Mark as building lot
                            cityData.SetCell(x, z, GridCell.BuildingLot);
                            totalLots++;
                        }
                    }
                }
            }
            
            Debug.Log($"Blocks generated: {totalLots} building lots identified");
        }
        
        /// <summary>
        /// Check if a position is near a road (within specified distance)
        /// </summary>
        private bool IsNearRoad(CityData cityData, int x, int z, int distance)
        {
            for (int dx = -distance; dx <= distance; dx++)
            {
                for (int dz = -distance; dz <= distance; dz++)
                {
                    int checkX = x + dx;
                    int checkZ = z + dz;
                    
                    if (cityData.IsValidPosition(checkX, checkZ))
                    {
                        GridCell cell = cityData.GetCell(checkX, checkZ);
                        if (cell == GridCell.Road || cell == GridCell.Intersection)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }
        
        /// <summary>
        /// Get all building lots in the grid
        /// </summary>
        public List<Vector2Int> GetBuildingLots(CityData cityData)
        {
            List<Vector2Int> lots = new List<Vector2Int>();
            
            for (int x = 0; x < cityData.Width; x++)
            {
                for (int z = 0; z < cityData.Height; z++)
                {
                    if (cityData.GetCell(x, z) == GridCell.BuildingLot)
                    {
                        lots.Add(new Vector2Int(x, z));
                    }
                }
            }
            
            return lots;
        }
    }
}
