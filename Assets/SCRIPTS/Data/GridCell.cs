namespace CityGenerator.Data
{
    /// <summary>
    /// Defines the type of each cell in the city grid
    /// </summary>
    public enum GridCell
    {
        Empty,          // Unassigned or park space
        Road,           // Road segment
        Intersection,   // Road intersection
        BuildingLot,    // Space allocated for a building
        PropSpace       // Space for props (trees, benches, etc.)
    }
}
