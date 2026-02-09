using UnityEngine;
using CityGenerator.Data;
using CityGenerator.Config;

namespace CityGenerator.Grid
{
    /// <summary>
    /// Handles initialization and management of the city grid
    /// </summary>
    public class GridGenerator
    {
        private CityGeneratorConfig config;
        private CityData cityData;
        
        public GridGenerator(CityGeneratorConfig config)
        {
            this.config = config;
        }
        
        /// <summary>
        /// Initialize the grid with the specified dimensions
        /// </summary>
        public CityData GenerateGrid()
        {
            cityData = new CityData(config.cityWidth, config.cityHeight, config.cellSize);
            Debug.Log($"Grid initialized: {config.cityWidth}x{config.cityHeight} cells, {config.cellSize}m per cell");
            return cityData;
        }
        
        /// <summary>
        /// Draw debug visualization of the grid
        /// </summary>
        public void DrawGizmos(CityData cityData, Vector3 origin)
        {
            if (cityData == null || !config.showDebugGizmos) return;
            
            for (int x = 0; x < cityData.Width; x++)
            {
                for (int z = 0; z < cityData.Height; z++)
                {
                    Vector3 cellCenter = origin + cityData.GridToWorld(x, z);
                    GridCell cellType = cityData.GetCell(x, z);
                    
                    // Set color based on cell type
                    switch (cellType)
                    {
                        case GridCell.Empty:
                            Gizmos.color = new Color(0.5f, 0.5f, 0.5f, 0.2f);
                            break;
                        case GridCell.Road:
                            Gizmos.color = new Color(0.3f, 0.3f, 0.3f, 0.8f);
                            break;
                        case GridCell.Intersection:
                            Gizmos.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);
                            break;
                        case GridCell.BuildingLot:
                            Gizmos.color = new Color(0.2f, 0.6f, 0.2f, 0.6f);
                            break;
                        case GridCell.PropSpace:
                            Gizmos.color = new Color(0.4f, 0.8f, 0.4f, 0.4f);
                            break;
                    }
                    
                    // Draw cell cube
                    Gizmos.DrawCube(cellCenter, Vector3.one * config.cellSize * 0.9f);
                    
                    // Draw grid lines
                    Gizmos.color = new Color(0f, 0f, 0f, 0.1f);
                    Gizmos.DrawWireCube(cellCenter, Vector3.one * config.cellSize);
                }
            }
        }
    }
}
