# 🎮 Rabbit Hunter 3D

A thrilling 3D hunting game built with Unity where players hunt rabbits using bows, arrows, and double-barrel guns across multiple levels with increasing difficulty.

## 🎯 Game Features

### Core Gameplay
- **Weapons**: Bow & Arrow (single shot) and Double-Barrel Gun (two shots before reload)
- **Scoring**: +5 points per rabbit kill
- **Ammo Management**: Limited ammunition per level
- **Progressive Difficulty**: 10 handcrafted levels + auto-generated levels

### Game Mechanics
- Real-time scoreboard display
- Limited ammo system
- Missed shots reduce ammo
- Rabbits move faster at higher levels
- Random terrain generation for levels 11+

### Controls
- **Mobile**: Touch controls with large tap zones
- **PC**: Keyboard and mouse support
- Start, Fire, Aim, Reload, Pause/Resume, Exit buttons

## 🏗️ Project Structure

```
Assets/
├── Scripts/           # C# game logic scripts
├── Prefabs/          # Reusable game objects
├── Materials/         # 3D materials and textures
├── Models/            # 3D models (rabbits, weapons, environment)
├── Scenes/            # Game scenes and levels
├── Audio/             # Sound effects and music
├── UI/                # User interface elements
└── Animations/        # Character and weapon animations
```

## 🚀 Getting Started

1. **Prerequisites**
   - Unity 2022.3 LTS or newer
   - Visual Studio 2019/2022 or Visual Studio Code

2. **Installation**
   - Clone this repository
   - Open the project in Unity Hub
   - Open the project in Unity

3. **Running the Game**
   - Open `Assets/Scenes/MainMenu.unity`
   - Press Play button in Unity Editor
   - Build for target platform (Android, iOS, PC)

## 🎮 Game Controls

- **Start**: Begin new game
- **Fire**: Shoot weapon
- **Aim**: Toggle aim mode (bow only)
- **Reload**: Reload weapon (gun only)
- **Pause**: Pause/resume game
- **Exit**: Return to main menu

## 🏆 Scoring System

- **Rabbit Kill**: +5 points
- **Headshot Bonus**: +2 extra points
- **Ammo Saver**: +3 bonus points (if ammo remaining)
- **Perfect Level**: +10 bonus points (no missed shots)

## 🌟 Level Progression

- **Levels 1-10**: Pre-designed levels with increasing difficulty
- **Levels 11+**: Auto-generated with:
  - Faster rabbit movement
  - Reduced ammo
  - Random terrain generation
  - More challenging hiding spots

## 🎨 Technical Features

- **Cross-Platform**: Android, iOS, and PC support
- **3D Graphics**: Professional-quality models and animations
- **Audio**: Immersive sound effects and background music
- **Performance**: Optimized for smooth gameplay on all devices
- **Save System**: Local leaderboard and progress tracking

## 🔧 Development

This project is built with Unity 3D and C#. The game architecture follows Unity best practices with:

- Modular script design
- Event-driven systems
- Object pooling for performance
- Responsive UI design
- Cross-platform input handling

## 📱 Platform Support

- **Android**: Touch-optimized controls
- **iOS**: Touch-optimized controls  
- **PC**: Keyboard and mouse support
- **WebGL**: Browser-based gameplay (optional)

## 🎵 Audio Credits

- Sound effects for weapons and animals
- Background hunting theme music
- UI interaction sounds

## 📄 License

This project is created for educational and entertainment purposes.

---

**Happy Hunting! 🐰🎯**
