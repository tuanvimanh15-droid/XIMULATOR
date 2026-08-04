# XIMULATOR Unity Prototype

XIMULATOR is a lightweight Unity 2022.3 prototype focused on a fast playable loop: explore the hospital yard, collect three supply pickups, and avoid the roaming security drone.

## Included Prototype Features
- Unity-style project layout with `Assets`, `Library`, `Logs`, and `ProjectSettings`
- Runtime-generated sample scene in `Assets/Scenes/MainScene.unity`
- Core scripts for game flow, input, player movement, enemy AI, UI, and audio feedback
- Placeholder 3D geometry created at runtime so the project opens cleanly without external art dependencies
- Pause, start, and game-over screens with HUD instructions

## Opening the Project
1. Open the repository root in **Unity 2022.3 LTS** or newer.
2. Load `Assets/Scenes/MainScene.unity` if it is not already open.
3. Press **Play** in the Unity Editor.

## Controls
- **WASD / Arrow Keys**: Move
- **E**: Interact / collect a nearby objective
- **Enter / Space**: Start or restart the mission
- **Esc**: Pause / resume

## Build Notes
- The sample scene is already listed in `ProjectSettings/ProjectSettings.asset` build settings.
- Build as a standalone desktop player from Unity's Build Settings window.

## Code Structure
- `Assets/Scripts/Prototype/PrototypeGameManager.cs` - runtime scene bootstrap and game state
- `Assets/Scripts/Prototype/InputManager.cs` - centralized input polling
- `Assets/Scripts/Prototype/PlayerController.cs` - player movement and interactions
- `Assets/Scripts/Prototype/EnemyController.cs` - simple patrol and chase AI
- `Assets/Scripts/Prototype/PrototypeUIManager.cs` - runtime HUD and menu creation
- `Assets/Scripts/Prototype/PrototypeAudioManager.cs` - procedural audio cues

## Extending the Prototype
This prototype is intentionally small and can be extended by replacing generated primitives with authored prefabs, wiring Unity's new input system, and adding more hospital management mechanics on top of the existing architecture notes in `ARCHITECTURE.md`.
