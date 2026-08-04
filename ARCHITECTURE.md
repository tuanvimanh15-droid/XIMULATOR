# XIMULATOR Architecture

## Overview
XIMULATOR is a 3D city and hospital management simulation game built with Unity. The game features a modular architecture with clear separation of concerns.

## Core Systems

### 1. Game Manager (GameManager.cs)
- Singleton pattern for global game state
- Initializes all manager systems
- Handles game pause/resume
- Controls game speed

### 2. Time System (TimeManager.cs)
- 24-hour game day cycle
- Real-time to game-time conversion
- Day/night cycle with sun rotation
- Time-based event system

### 3. City Management (CityManager.cs)
- Grid-based world system
- Building placement validation
- Building management
- Grid-to-world position conversion

### 4. Resource Management (ResourceManager.cs)
- Currency (Money)
- Building Materials
- Food supplies
- Medicine inventory
- Energy production

### 5. NPC System (NPCManager.cs)
- NPC spawning and management
- AI state machine (Idle, Working, Walking, etc.)
- Job queue system
- Happiness and energy tracking
- Skill progression

### 6. Hospital Management (HospitalManager.cs)
- Multiple hospital support
- Patient admission/discharge
- Staff hiring and management
- Department organization
- Reputation tracking

### 7. UI System (UIManager.cs)
- HUD display panels
- Resource counter
- Time display
- NPC statistics
- Hospital status
- Pause menu

## Supporting Systems

### Pathfinding (PathfindingAStar.cs)
- A* algorithm implementation
- 8-directional movement
- Obstacle avoidance
- Path validation

## Data Structures

### Building
```csharp
- Id: unique identifier
- BuildingType: Residential, Commercial, Hospital, etc.
- GridX, GridY: position
- Width, Height: dimensions
- ConstructionProgress: 0-100%
- IsConstructed: boolean
- Capacity: max occupants
- CurrentOccupants: current count
```

### NPC
```csharp
- Id: unique identifier
- Name: NPC name
- Position: world position
- CurrentJob: assigned job
- Happiness: 0-100
- Energy: 0-100
- State: NPCState enum
- Skills: list of skill strings
```

### Hospital
```csharp
- Id: unique identifier
- Name: hospital name
- Position: world location
- TotalBeds, OccupiedBeds: capacity
- Staff: list of hospital staff
- Departments: list of departments
- Patients: list of admitted patients
- Reputation: 0-100
```

## Event System

### ResourceManager Events
- `OnResourcesChanged(Resources)` - triggered when any resource changes

### TimeManager Events
- `OnTimeChanged(int hour, int minute)` - triggered every game minute
- `OnDayChanged(int day)` - triggered at midnight

## Enums

### BuildingType
- Residential
- Commercial
- Hospital
- Park
- Road
- PowerPlant
- School

### NPCState
- Idle
- Walking
- Working
- Eating
- Sleeping
- Resting

### JobType
- Construction
- Cleaning
- Maintenance
- Medical
- Security
- Service

### StaffPosition
- Doctor
- Nurse
- Surgeon
- Technician
- Administrator
- Cleaner

## Directory Structure
```
Assets/
├── Scripts/
│   ├── Core/
│   │   ├── GameManager.cs
│   │   ├── TimeManager.cs
│   │   ├── CityManager.cs
│   │   ├── ResourceManager.cs
│   ├── Managers/
│   │   ├── NPCManager.cs
│   │   ├── HospitalManager.cs
│   │   ├── UIManager.cs
│   └── Pathfinding/
│       └── PathfindingAStar.cs
├── Prefabs/
├── Scenes/
├── Models/
└── Materials/
```

## Design Patterns Used

1. **Singleton Pattern** - GameManager for global access
2. **Observer Pattern** - Event system for resource/time changes
3. **State Machine** - NPC states
4. **Object Pool** - NPC and job management
5. **Factory Pattern** - Building and NPC creation

## Future Enhancements

1. Save/Load system (JSON/binary serialization)
2. Advanced NPC AI with decision trees
3. Multiple hospitals with logistics
4. Public transportation system
5. Natural disasters
6. Social media/reputation system
7. Multiplayer support
8. Advanced graphics (shaders, particles)
9. Sound system (music, SFX)
10. Mobile port (iOS/Android)
