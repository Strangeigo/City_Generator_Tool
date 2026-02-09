using UnityEngine;
using CityGenerator.Data;
using CityGenerator.Config;

namespace CityGenerator.Props
{
    /// <summary>
    /// Handles placement of props (trees, benches, etc.)
    /// This is a foundation class for future expansion
    /// </summary>
    public class PropGenerator
    {
        private CityGeneratorConfig config;
        private System.Random random;
        
        public PropGenerator(CityGeneratorConfig config, System.Random random)
        {
            this.config = config;
            this.random = random;
        }
        
        /// <summary>
        /// Place props in designated prop spaces
        /// </summary>
        public void GenerateProps(CityData cityData, Transform parent, GameObject propPrefab)
        {
            if (propPrefab == null)
            {
                Debug.Log("No prop prefabs assigned, skipping prop placement");
                return;
            }
            
            int placedProps = 0;
            
            for (int x = 0; x < cityData.Width; x++)
            {
                for (int z = 0; z < cityData.Height; z++)
                {
                    GridCell cell = cityData.GetCell(x, z);
                    
                    if (cell == GridCell.PropSpace)
                    {
                        // 50% chance to place a prop
                        if (random.NextDouble() > 0.5f)
                        {
                            Vector3 position = cityData.GridToWorld(x, z);
                            Quaternion rotation = Quaternion.Euler(0, random.Next(0, 360), 0);
                            
                            GameObject prop = Object.Instantiate(propPrefab, position, rotation, parent);
                            prop.name = $"Prop_{x}_{z}";
                            placedProps++;
                        }
                    }
                }
            }
            
            Debug.Log($"Props placed: {placedProps} props");
        }
    }
}
