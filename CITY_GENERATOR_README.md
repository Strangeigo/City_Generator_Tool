# City Generator - Documentation

A modular procedural city generation system for Unity that creates grid-based cities with roads, buildings, and props.

## Quick Start Guide

### 1. Create Placeholder Prefabs (For Testing)
Before importing your Polycity assets, create test prefabs:
- In Unity menu: **City Generator > Create Placeholder Prefabs**
- This creates simple colored cubes in `Assets/PREFABS/`

### 2. Create Configuration Asset
- Right-click in Project window
- Select **Create > City Generator > Config**
- Name it (e.g., "DefaultCityConfig")
- Adjust parameters:
  - **City Width/Height**: Grid dimensions (20x20 recommended for testing)
  - **Cell Size**: Size of each grid cell in units (2m default)
  - **Block Size**: Cells between roads (5 = smaller blocks, 10 = larger blocks)
  - **Road Width**: Width of roads in cells (1 recommended)
  - **Building Density**: 0-1, percentage of lots with buildings (0.7 = 70%)
  - **Building Setback**: Distance from roads (0 = buildings touch roads)

### 3. Set Up the Generator
1. Create empty GameObject in scene (name it "CityGenerator")
2. Add **GRID_MANAGER** component
3. Assign your config asset
4. Assign prefabs:
   - **Road Prefab**: Road_Placeholder
   - **Intersection Prefab**: Intersection_Placeholder
   - **Building Prefabs**: Add all 3 building placeholders to the list
   - **Prop Prefab**: Prop_Tree_Placeholder

### 4. Generate Your City
- Click **Generate City** button in the Inspector
- City will generate at the GameObject's position
- View in Scene view to see color-coded grid:
  - Dark gray: Roads
  - Darker gray: Intersections
  - Green: Building lots
  - Light green: Prop spaces

### 5. Clear and Regenerate
- Click **Clear City** to remove all generated objects
- Modify config parameters
- Click **Generate City** again to see changes

## Architecture Overview

### Core Classes

**GRID_MANAGER** (Orchestrator)
- Main component attached to GameObject
- Coordinates entire generation pipeline
- Manages prefab references and parent hierarchy

**CityGeneratorConfig** (ScriptableObject)
- Stores all generation parameters
- Can create multiple configs for different city styles
- Validation ensures sensible values

### Generation Pipeline

1. **GridGenerator** - Creates 2D grid data structure
2. **RoadGenerator** - Marks road cells and places road prefabs
3. **BlockGenerator** - Identifies blocks and building lots
4. **BuildingGenerator** - Places buildings with density control
5. **PropGenerator** - Places decorative props

### Data Structures

**GridCell** (Enum)
- Empty, Road, Intersection, BuildingLot, PropSpace

**CityData** (Class)
- 2D array of GridCell types
- Grid-to-world coordinate conversion
- Validation and bounds checking

## Customization

### Adding More Building Variety
1. Create more building prefabs (or import Polycity assets)
2. Add them to the Building Prefabs list
3. System randomly selects from available prefabs

### Adjusting City Layout
- **Smaller blocks**: Reduce block size (3-4)
- **Wider roads**: Increase road width (2-3)
- **Sparser buildings**: Reduce building density (0.3-0.5)
- **No setbacks**: Set building setback to 0

### Using Different Seeds
- Set Random Seed to specific number for reproducible cities
- Set to 0 for different city each time

## Replacing Placeholders with Polycity Assets

When you import Polycity:
1. Locate road/building/prop prefabs in asset package
2. Replace placeholder prefabs in GRID_MANAGER with real assets
3. Ensure prefab origins are at ground level
4. Buildings should face forward (positive Z in Unity)
5. Regenerate city

## Debug Visualization

Enable **Show Debug Gizmos** in config to see grid in Scene view:
- Each cell colored by type
- Grid lines show cell boundaries
- Useful for understanding generation logic

## Extending the System

### Add New Cell Types
1. Add to `GridCell` enum
2. Handle in generator classes
3. Add color in `GridGenerator.DrawGizmos()`

### Create Custom Generators
1. Create new class in appropriate namespace
2. Follow existing generator pattern
3. Add to generation pipeline in GRID_MANAGER

### Add Zone Types (Future)
- Modify `BlockGenerator` to support different zones
- Create zone-specific building pools
- Assign zones based on distance from center

## Troubleshooting

**No city appears**
- Check config is assigned
- Ensure at least road and building prefabs are assigned
- Check Console for error messages

**City is too small/large**
- Adjust city width/height in config
- Consider cell size (2m good for human scale)

**Buildings overlap roads**
- Increase building setback
- Check building prefab pivot is at center/bottom

**Not enough buildings**
- Increase building density
- Increase city size or reduce block size

## File Structure

```
Assets/
  SCRIPTS/
    GRID_MANAGER.cs (Main orchestrator)
    Config/
      CityGeneratorConfig.cs (Config asset)
    Data/
      GridCell.cs (Cell type enum)
      CityData.cs (Grid data structure)
    Grid/
      GridGenerator.cs (Grid initialization)
    Roads/
      RoadGenerator.cs (Road placement)
    Blocks/
      BlockGenerator.cs (Block identification)
    Buildings/
      BuildingGenerator.cs (Building placement)
    Props/
      PropGenerator.cs (Prop placement)
    Editor/
      GridManagerEditor.cs (Custom inspector)
      PlaceholderPrefabCreator.cs (Utility)
  PREFABS/
    Roads/ (Road prefabs)
    Buildings/ (Building prefabs)
    Props/ (Prop prefabs)
```

## Future Enhancements

- Mixed/organic road layouts
- Different district types (residential, commercial, industrial)
- More sophisticated building placement (multi-cell buildings)
- Road types (main streets, alleys)
- Parks and plazas
- Terrain integration
- Runtime generation support
