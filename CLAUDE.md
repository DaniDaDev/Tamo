# Tamo - Unity 6 Game Project

## Project Overview

**Tamo** is a Unity 6 (6000.3.5f1) game project in early development, structured as a modern game development template with production-ready tooling and architecture. The project is configured for Windows Standalone as the primary target, with Android support.

**Current Status**: Template/Foundation stage - core frameworks integrated, minimal custom gameplay code.

**Purpose**: Establish a solid architectural foundation using industry best practices (dependency injection, modern rendering, action-based input) before implementing game-specific features.

## Technology Stack

### Core Engine
- **Unity 6 LTS** (6000.3.5f1) - Latest long-term support version
- **C# 9.0** - .NET Standard 2.1 / .NET Framework 4.7.1
- **Universal Render Pipeline (URP) 17.3.0** - Modern optimized rendering

### Key Frameworks
- **Extenject 9.3.1** (via OpenUPM) - Dependency injection framework for clean architecture
  - Configuration: [Tamo/Packages/manifest.json:2-10](Tamo/Packages/manifest.json#L2-L10)
  - Integration: [Tamo/Packages/manifest.json:20](Tamo/Packages/manifest.json#L20)

- **Unity Input System 1.17.0** - Action-based input with multi-device support
  - Actions configured in: [Tamo/Assets/InputSystem_Actions.inputactions](Tamo/Assets/InputSystem_Actions.inputactions)
  - Supported devices: Keyboard/Mouse, Gamepad, Touch, XR, Joystick

- **Unity Test Framework 1.6.0** - Unit and integration testing infrastructure

### Rendering & Graphics
- **URP Forward/Deferred Rendering** - Platform-optimized renderers (PC/Mobile variants)
- **Post-Processing** - Volume profiles for visual effects
- **Linear Color Space** - Physically accurate lighting and rendering

### Additional Systems
- **AI Navigation 2.0.9** - NavMesh pathfinding and agent behavior
- **Timeline 1.8.10** - Cinematic sequences and animation orchestration
- **Visual Scripting 1.9.9** - Node-based visual programming option
- **UI Toolkit** - Modern declarative UI framework

## Project Structure

### Core Directories

```
Tamo/
├── Assets/                          # All game content and code
│   ├── Scenes/                      # Game levels and scenes
│   │   └── SampleScene.unity        # Default scene
│   ├── Settings/                    # URP renderer & quality settings
│   │   ├── PC_RPAsset.asset         # Desktop render pipeline asset
│   │   ├── Mobile_RPAsset.asset     # Mobile render pipeline asset
│   │   └── *VolumeProfile.asset     # Post-processing configurations
│   ├── TutorialInfo/                # Built-in tutorial system (removable)
│   │   ├── Scripts/                 # ScriptableObject + Custom Editor examples
│   │   └── Layout.wlt               # Editor layout configuration
│   └── InputSystem_Actions.inputactions  # Input action definitions
│
├── ProjectSettings/                 # Unity project configuration
│   ├── ProjectSettings.asset        # Core project settings
│   ├── EditorSettings.asset         # Editor preferences
│   ├── GraphicsSettings.asset       # Graphics and shader settings
│   ├── QualitySettings.asset        # Quality levels configuration
│   └── URPProjectSettings.asset     # URP-specific settings
│
├── Packages/                        # Package dependencies
│   └── manifest.json                # NPM-style package declarations
│
├── Library/                         # Unity build cache (git-ignored)
├── Logs/                            # Build and runtime logs (git-ignored)
├── UserSettings/                    # Per-user editor settings (git-ignored)
│
├── Tamo.sln                         # Visual Studio solution
├── Assembly-CSharp.csproj           # Runtime C# project
└── Assembly-CSharp-Editor.csproj    # Editor C# project
```

### Key File Purposes

| Path | Purpose |
|------|---------|
| `Assets/Scenes/` | Game levels, menus, and scene files |
| `Assets/Settings/` | URP renderers, volume profiles, graphics presets |
| `Assets/Scripts/` | Game code (currently minimal, expand here) |
| `ProjectSettings/` | Unity engine configuration (physics, input, quality, tags) |
| `Packages/manifest.json` | Dependency versions and scoped registries |

## Development Workflow

### Opening the Project

1. Open Unity Hub
2. Add project from `Tamo/` directory
3. Ensure Unity 6000.3.5f1 is installed
4. Unity will automatically resolve packages on first load

### Building the Project

**Via Unity Editor**:
- File → Build Settings → Select platform → Build / Build And Run
- Default platform: Windows Standalone (x64)

**Via Command Line**:
```bash
# Build Windows Standalone
"C:\Program Files\Unity\Hub\Editor\6000.3.5f1\Editor\Unity.exe" -quit -batchmode -projectPath "path/to/Tamo" -buildWindows64Player "Build/Tamo.exe"

# Build Android APK
"C:\Program Files\Unity\Hub\Editor\6000.3.5f1\Editor\Unity.exe" -quit -batchmode -projectPath "path/to/Tamo" -buildTarget Android -executeMethod BuildScript.Build
```

### Running Tests

**Via Unity Test Runner**:
- Window → General → Test Runner
- Select EditMode or PlayMode tab
- Click "Run All" or run specific tests

**Via Command Line**:
```bash
Unity.exe -runTests -batchmode -projectPath "path/to/Tamo" -testResults "results.xml" -testPlatform EditMode
```

### Code Editing

**Preferred IDEs**:
- JetBrains Rider 3.0.38 (integrated)
- Visual Studio 2022 (integrated)
- Visual Studio Code (with C# extensions)

**Opening scripts**:
- Double-click any `.cs` file in Unity Editor
- Opens in default IDE configured in Edit → Preferences → External Tools

## Input System

The project uses the new Input System with pre-configured actions.

**Configured Actions**: [Tamo/Assets/InputSystem_Actions.inputactions](Tamo/Assets/InputSystem_Actions.inputactions)

| Action | Default Binding | Purpose |
|--------|----------------|---------|
| Move | WASD / Left Stick | Character movement |
| Look | Mouse / Right Stick | Camera/character rotation |
| Jump | Space / A Button | Jump action |
| Attack | Left Mouse / RT | Primary attack |
| Interact | E / X Button | Object interaction (hold) |
| Sprint | Shift / LStick Press | Sprint/run |
| Crouch | Ctrl / B Button | Crouch/sneak |
| Previous/Next | Q/Tab / LB/RB | Switch/cycle actions |

**Using in code**: Reference actions via `InputActionReference` or `PlayerInput` component callbacks.

## Package Management

Packages are managed via Unity Package Manager with OpenUPM scoped registry.

**Registry Configuration**: [Tamo/Packages/manifest.json:2-10](Tamo/Packages/manifest.json#L2-L10)

**Adding Packages**:
- Official Unity packages: Window → Package Manager → Unity Registry
- OpenUPM packages: Edit `manifest.json` and add to dependencies
- Git packages: Use `git+https://...` URLs in dependencies

**Updating Packages**:
```bash
# Update specific package via manifest.json
"com.unity.inputsystem": "1.17.1"

# Or use Package Manager UI
Window → Package Manager → Select package → Update button
```

## Dependency Injection (Extenject)

The project uses Extenject for dependency injection. No installers exist yet (early stage).

**Getting Started with DI**:
1. Create installers inheriting from `MonoInstaller` or `ScriptableObjectInstaller`
2. Use `[Inject]` attribute for field injection in MonoBehaviours
3. Bind dependencies in installer's `InstallBindings()` method
4. Attach installers to scene contexts

**Documentation**: See [.claude/docs/architectural_patterns.md#dependency-injection-extenjectzenject](.claude/docs/architectural_patterns.md#dependency-injection-extenjectzenject)

## Additional Documentation

For specialized topics and deeper architectural guidance, consult these documents:

- **[Architectural Patterns](.claude/docs/architectural_patterns.md)** - Dependency injection, ScriptableObjects, Custom Editors, URP patterns, Input System architecture, testing strategies, and multi-platform considerations

## Common Tasks

### Creating New Gameplay Code
1. Create scripts in `Assets/Scripts/` (create directory if needed)
2. Organize by feature/system (e.g., `Scripts/Player/`, `Scripts/Combat/`, `Scripts/UI/`)
3. Use dependency injection for cross-system dependencies
4. Reference input actions from `InputSystem_Actions.inputactions`

### Adding New Scenes
1. File → New Scene → Select URP template
2. Save to `Assets/Scenes/`
3. Add to build settings: File → Build Settings → Add Open Scenes

### Configuring Rendering
- **PC Renderer**: [Tamo/Assets/Settings/PC_RPAsset.asset](Tamo/Assets/Settings/PC_RPAsset.asset)
- **Mobile Renderer**: [Tamo/Assets/Settings/Mobile_RPAsset.asset](Tamo/Assets/Settings/Mobile_RPAsset.asset)
- **Post-Processing**: Edit volume profiles in `Assets/Settings/`

### Removing Tutorial Assets
- Select Readme asset in Project window
- Click "Remove Readme Assets" button in Inspector
- Deletes `Assets/TutorialInfo/` and root Readme asset

## Git Workflow

**Ignored by default** (.gitignore recommended):
- `Library/` - Unity cache
- `Logs/` - Build logs
- `UserSettings/` - Per-user preferences
- `Temp/` - Temporary files
- `*.csproj`, `*.sln` - Generated project files

**Committed to repository**:
- `Assets/` - All game content
- `Packages/manifest.json` - Package dependencies
- `ProjectSettings/` - Project configuration
