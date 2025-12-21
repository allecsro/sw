# Steal a Kendama

A multiplayer mobile game for iOS where players manage bases, collect kendamas, and compete across public and private servers.

## Project Status

**Development Phase**: Initial Setup
**Platform**: iOS (via TestFlight)
**Framework**: Unity 2022 LTS
**Backend**: Firebase (Realtime Database, Authentication, Cloud Functions)

## Documentation

- [Full Implementation Plan](./implementation_plan_001.md) - Complete architecture and development phases
- [Game Specification](./specs_steal_a_kendama.md) - Original game requirements (Romanian)

## Project Structure

```
steal-a-kendama/
├── unity-client/          # Unity game project
│   ├── Assets/
│   │   ├── Scenes/       # Game scenes
│   │   ├── Scripts/      # C# game logic
│   │   ├── Prefabs/      # Reusable game objects
│   │   └── ...
│   └── ProjectSettings/
├── firebase/              # Firebase backend
│   └── functions/        # Cloud Functions
├── docs/                  # Additional documentation
└── implementation_plan_001.md
```

## Development Setup

### Prerequisites

1. **Unity Hub** - Install Unity 2022 LTS
2. **Xcode** - For iOS builds (macOS required)
3. **Firebase Account** - Create project at console.firebase.google.com
4. **Git** - Version control

### Firebase Setup

1. Create Firebase project
2. Add iOS app to project
3. Download `GoogleService-Info.plist`
4. Place in `unity-client/Assets/`
5. Enable Authentication (Email/Password)
6. Create Realtime Database
7. Deploy security rules

### Unity Setup

1. Open `unity-client/` in Unity Hub
2. Import Firebase SDK for Unity
3. Configure iOS build settings
4. Set bundle identifier
5. Configure signing certificate

## Game Features

### Core Gameplay
- **Base Building**: Manage grid-based storage for kendamas
- **Collection**: Gather kendamas of different rarities (Rare, Special, OG)
- **Passive Income**: Earn coins from placed kendamas
- **Rebirth System**: Reset progress for permanent upgrades
- **Security Gates**: Protect your base from theft

### Multiplayer
- **Public Servers**: Join servers with up to 6 players
- **Private Servers**: Create invite-only servers
- **Stealing Mechanics**: Take kendamas from other players
- **Real-time Sync**: Live multiplayer interactions

### Progression
- **Rebirth System**: Max 20 rebirths for admins
- **Grid Expansion**: Increase storage with rebirths
- **Admin Roles**: Owner, Super Admin, Regular Admin with special abilities
- **Events**: Seasonal themes (Taco, Christmas, Horror)

## Development Phases

1. ✓ **Phase 1**: Core Setup & Authentication
2. **Phase 2**: Base Building & Grid System
3. **Phase 3**: Economy & Kendama System
4. **Phase 4**: Rebirth System
5. **Phase 5**: Multiplayer & Server System
6. **Phase 6**: Stealing Mechanics
7. **Phase 7**: Admin Systems
8. **Phase 8**: Events System
9. **Phase 9**: Polish & iOS Build

## Current Progress

### Completed
- ✓ Project structure created
- ✓ Firebase integration scripts (FirebaseManager, AuthManager, DatabaseManager)
- ✓ Core management scripts (GameManager, SceneController)
- ✓ Player data structures (PlayerData, PlayerController)
- ✓ Economy system (CurrencyManager, IncomeCalculator)
- ✓ Kendama system (KendamaData, KendamaDatabase)

### In Progress
- Setting up Unity scenes
- Creating UI components
- Implementing authentication flow

### Next Steps
- Complete Phase 1 (Authentication & Core Setup)
- Begin Phase 2 (Base Building & Grid System)

## Tech Stack

- **Frontend**: Unity (C#), 3D Isometric View
- **Backend**: Firebase Realtime Database
- **Authentication**: Firebase Auth
- **Functions**: Firebase Cloud Functions (TypeScript/Node.js)
- **Platform**: iOS (TestFlight deployment)

## Timeline

Estimated completion: 6-7 weeks for full implementation

See [implementation_plan_001.md](./implementation_plan_001.md) for detailed timeline.

## License

Private project - All rights reserved
