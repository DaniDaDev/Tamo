# Architectural Patterns

This document outlines the key architectural patterns, design decisions, and conventions used in the Tamo Unity project.

## Dependency Injection (Extenject/Zenject)

The project uses **Extenject 9.3.1** (formerly Zenject) for dependency injection, integrated via OpenUPM scoped registry.

**Configuration**: [Tamo/Packages/manifest.json:2-10](Tamo/Packages/manifest.json#L2-L10)

**When to use**:
- Inject services, managers, and system dependencies into MonoBehaviours
- Create installers for scene-specific and project-wide bindings
- Avoid singleton patterns and static dependencies
- Use constructor injection for testability

**Key conventions**:
- Create installer scripts that inherit from `MonoInstaller` or `ScriptableObjectInstaller`
- Use `[Inject]` attribute for field/property injection in MonoBehaviours
- Prefer constructor injection for non-MonoBehaviour classes
- Follow the Container → Installer → Binding pattern

## ScriptableObject Data Pattern

Unity's ScriptableObject pattern is used for configuration data and editor content.

**Example**: [Tamo/Assets/TutorialInfo/Scripts/Readme.cs:4-16](Tamo/Assets/TutorialInfo/Scripts/Readme.cs#L4-L16)

**When to use**:
- Game configuration data (settings, balance values)
- Shared data between scenes
- Asset-based content (dialogue, items, enemies)
- Editor tools and documentation systems

**Key conventions**:
- Make classes inherit from `ScriptableObject`
- Use `[Serializable]` for nested data structures
- Store instances as `.asset` files in the Assets folder
- Use `[CreateAssetMenu]` for easy instance creation

## Custom Editor Pattern

Custom inspectors enhance the Unity Editor experience for specific types.

**Example**: [Tamo/Assets/TutorialInfo/Scripts/Editor/ReadmeEditor.cs:9-11](Tamo/Assets/TutorialInfo/Scripts/Editor/ReadmeEditor.cs#L9-L11)

**When to use**:
- Provide better UX for complex data types
- Add validation and helper buttons
- Create specialized editing workflows
- Build custom tools and wizards

**Key conventions**:
- Place editor scripts in `Editor/` folders
- Use `[CustomEditor(typeof(YourType))]` attribute
- Override `OnInspectorGUI()` for custom inspector layout
- Use `[InitializeOnLoad]` for editor startup logic

**Editor initialization pattern**: [Tamo/Assets/TutorialInfo/Scripts/Editor/ReadmeEditor.cs:19-22](Tamo/Assets/TutorialInfo/Scripts/Editor/ReadmeEditor.cs#L19-L22)

## Universal Render Pipeline (URP) Architecture

The project uses URP for modern, optimized rendering.

**Configuration**: [Tamo/Packages/manifest.json:19](Tamo/Packages/manifest.json#L19)

**Key components**:
- **Renderer Assets**: Platform-specific renderers (PC/Mobile) in `Assets/Settings/`
- **Volume Profiles**: Post-processing and scene-specific rendering settings
- **Forward/Deferred Rendering**: Configurable per platform

**When to use**:
- Custom render features for special effects
- Volume overrides for per-scene visual settings
- Shader Graph for visual shader authoring
- Camera stacking for UI and overlay cameras

**Conventions**:
- Store renderer assets and volume profiles in `Assets/Settings/`
- Use Global Volume for project-wide post-processing
- Use Local Volumes for location-specific effects
- Tag cameras appropriately (Overlay, Base)

## New Input System (Action-Based)

Action-based input system with composable controls and multi-device support.

**Configuration**: [Tamo/Assets/InputSystem_Actions.inputactions](Tamo/Assets/InputSystem_Actions.inputactions)
**Package**: [Tamo/Packages/manifest.json:17](Tamo/Packages/manifest.json#L17)

**Architecture**:
- **Input Actions Asset**: Centralized action definitions
- **Action Maps**: Context-based groupings (Player, UI, Menu)
- **Actions**: High-level gameplay actions (Move, Jump, Attack)
- **Bindings**: Device-specific input mappings

**Supported devices**:
- Keyboard & Mouse
- Gamepad (Xbox/PlayStation layout)
- Touch (mobile)
- XR Controllers
- Joystick

**When to use**:
- Reference Input Actions Asset in player controllers
- Use `PlayerInput` component for auto-instantiation and event callbacks
- Subscribe to action events via `InputAction.performed`, `started`, `canceled`
- Use `InputActionReference` in MonoBehaviours for editor-assignable actions

**Conventions**:
- Keep all input actions in the main `.inputactions` asset
- Group related actions into Action Maps
- Use `CallbackContext` pattern for reading input values
- Enable/disable Action Maps based on game state (gameplay, menu, cutscene)

## C# and .NET Configuration

**Language**: C# 9.0
**Framework**: .NET Standard 2.1
**Target**: .NET 4.7.1

**Modern C# features available**:
- Nullable reference types
- Pattern matching enhancements
- Init-only properties
- Records (limited support)
- Target-typed new expressions

**Conventions**:
- Use nullable annotations for safer null handling
- Prefer modern C# patterns (pattern matching, switch expressions)
- Follow Unity's serialization constraints (no properties with only getters)

## Assembly Definition Strategy

**Current state**: Early development (only Unity-generated assemblies)

**When implementing**:
- Create Assembly Definitions (.asmdef) for major subsystems
- Separate Runtime and Editor code into different assemblies
- Define explicit dependencies to reduce compilation time
- Structure: `Game.Core`, `Game.Gameplay`, `Game.UI`, `Game.Editor`

**Benefits**:
- Faster iteration (only changed assemblies recompile)
- Clear dependency graphs
- Better code organization
- Test assemblies can reference specific modules

## Package Management

Uses Unity Package Manager with OpenUPM scoped registry for third-party packages.

**Registry configuration**: [Tamo/Packages/manifest.json:2-10](Tamo/Packages/manifest.json#L2-L10)

**Conventions**:
- Use Unity Package Manager for official Unity packages
- Use OpenUPM scoped registry for community packages (Extenject)
- Lock package versions in manifest.json
- Document package purposes in project documentation

## Testing Strategy

Unity Test Framework is integrated but no custom tests exist yet.

**Package**: [Tamo/Packages/manifest.json:21](Tamo/Packages/manifest.json#L21)

**When implementing tests**:
- Create `Tests/` folders in assemblies
- Use `EditMode` tests for logic without Unity lifecycle
- Use `PlayMode` tests for gameplay and scene-dependent code
- Test assemblies should reference the assemblies they test

**Recommended patterns**:
- Unit test game logic through dependency-injected services
- Integration test gameplay systems in PlayMode
- Use NSubstitute or similar for mocking dependencies
- Follow Arrange-Act-Assert pattern

## Navigation and AI

Navigation system for pathfinding and agent movement.

**Package**: [Tamo/Packages/manifest.json:13](Tamo/Packages/manifest.json#L13)

**When to use**:
- NavMesh for AI pathfinding
- NavMeshAgent component for automated movement
- NavMeshObstacles for dynamic obstacles
- OffMeshLinks for jumps, teleports, and special traversal

## Multi-Platform Considerations

**Target platforms**:
- Windows Standalone (primary)
- Android (configured)
- Extensible to other platforms via URP and Input System

**Conventions**:
- Use platform-specific renderer assets (PC/Mobile)
- Test input on target devices (gamepad, touch, keyboard)
- Use platform-dependent compilation (`#if UNITY_ANDROID`) sparingly
- Prefer runtime detection over compile-time switches
