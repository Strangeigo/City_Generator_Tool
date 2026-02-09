using UnityEngine;

namespace CityGenerator.Data
{
    /// <summary>
    /// Holds the complete grid data for the generated city
    /// </summary>
    public class CityData
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public float CellSize { get; private set; }
        
        private GridCell[,] grid;
        
        public CityData(int width, int height, float cellSize)
        {
            Width = width;
            Height = height;
            CellSize = cellSize;
            grid = new GridCell[width, height];
            
            // Initialize all cells as empty
            for (int x = 0; x < width; x++)
            {
                for (int z = 0; z < height; z++)
                {
                    grid[x, z] = GridCell.Empty;
                }
            }
        }
        
        /// <summary>
        /// Get the cell type at a specific grid position
        /// </summary>
        public GridCell GetCell(int x, int z)
        {
            if (!IsValidPosition(x, z))
                return GridCell.Empty;
            
            return grid[x, z];
        }
        
        /// <summary>
        /// Set the cell type at a specific grid position
        /// </summary>
        public void SetCell(int x, int z, GridCell cellType)
        {
            if (IsValidPosition(x, z))
            {
                grid[x, z] = cellType;
            }
        }
        
        /// <summary>
        /// Check if a position is within the grid bounds
        /// </summary>
        public bool IsValidPosition(int x, int z)
        {
            return x >= 0 && x < Width && z >= 0 && z < Height;
        }
        
        /// <summary>
        /// Convert grid coordinates to world position
        /// </summary>
        public Vector3 GridToWorld(int x, int z)
        {
            return new Vector3(x * CellSize, 0, z * CellSize);
        }
        
        /// <summary>
        /// Convert world position to grid coordinates
        /// </summary>
        public Vector2Int WorldToGrid(Vector3 worldPos)
        {
            int x = Mathf.RoundToInt(worldPos.x / CellSize);
            int z = Mathf.RoundToInt(worldPos.z / CellSize);
            return new Vector2Int(x, z);
        }
    }
}
