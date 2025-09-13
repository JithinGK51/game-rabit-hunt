# Rabbit Hunter 3D - Installation Guide

## Prerequisites

- **Unity 2022.3.21f1 LTS** or later
- **Visual Studio 2019/2022** or **Visual Studio Code** (for C# editing)
- **Git** (for version control)

## Installation Steps

### 1. Clone the Repository
```bash
git clone <repository-url>
cd "test game"
```

### 2. Open in Unity
1. Launch Unity Hub
2. Click "Open" → "Add project from disk"
3. Navigate to the project folder and select it
4. Unity will automatically detect the project and open it

### 3. Project Setup
1. Wait for Unity to import all assets and scripts
2. Open the `GameScene` from `Assets/Scenes/GameScene.unity`
3. Ensure all scripts are properly attached to their respective GameObjects

### 4. Build Configuration
1. Go to `File` → `Build Settings`
2. Select your target platform (PC, Android, iOS)
3. Click "Build" to create an executable

## Project Structure

```
Assets/
├── Scripts/           # C# game logic scripts
├── Scenes/           # Unity scene files
├── Prefabs/          # Reusable game objects
├── Materials/         # 3D materials and textures
├── Models/           # 3D models (rabbits, weapons, environment)
├── Audio/            # Sound effects and music
└── UI/               # User interface elements
```

## Scripts Overview

- **GameManager.cs** - Core game logic and state management
- **PlayerController.cs** - Player input and movement
- **Weapon.cs** - Abstract weapon system
- **Bow.cs** - Bow and arrow implementation
- **Gun.cs** - Double-barrel gun implementation
- **RabbitBehavior.cs** - Rabbit AI and behavior
- **UIManager.cs** - User interface management
- **AudioManager.cs** - Audio system management

## Controls

### PC Controls
- **WASD** - Move
- **Mouse** - Look around
- **Left Click** - Fire weapon
- **R** - Reload
- **Tab** - Switch weapons
- **Escape** - Pause/Menu

### Mobile Controls
- **Joystick** - Move
- **Touch** - Look around
- **Fire Button** - Fire weapon
- **Reload Button** - Reload
- **Weapon Switch** - Switch weapons

## Troubleshooting

### Common Issues

1. **Scripts not compiling**
   - Ensure Unity version is 2022.3.21f1 or later
   - Check that all scripts are in the `Assets/Scripts/` folder

2. **Missing references**
   - Verify all GameObjects have the correct scripts attached
   - Check that prefab references are properly set

3. **Build errors**
   - Ensure all required packages are installed
   - Check platform-specific settings in Player Settings

### Performance Tips

- Use LOD (Level of Detail) for distant objects
- Enable occlusion culling for large environments
- Optimize texture sizes for mobile platforms
- Use object pooling for frequently spawned objects

## Support

For issues or questions:
1. Check the Unity Console for error messages
2. Review the script documentation in code comments
3. Ensure all dependencies are properly installed

## Next Steps

After successful installation:
1. Customize game settings in the GameManager
2. Add your own 3D models and textures
3. Modify difficulty settings for different levels
4. Add new weapons or game mechanics
5. Test on target platforms
