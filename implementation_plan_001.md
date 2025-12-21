# "Steal a Kendama" - Implementation Plan

**Last Updated**: 2025-12-21
**Status**: In Development - Phase 1 & 2 Scripts Complete

## Project Overview
A multiplayer mobile game for iOS where players manage bases, collect kendamas, and steal from other players across public and private servers.

## Current Development Progress

### Completed Components ✓

#### Core Systems
- ✓ Firebase integration (FirebaseManager, AuthManager, DatabaseManager)
- ✓ Game management (GameManager, SceneController)
- ✓ Player system (PlayerData, PlayerController)

#### Economy & Kendama
- ✓ Currency management with large number formatting
- ✓ Passive income calculation system
- ✓ Kendama data structures (3 rarities: Rare, Special, OG)
- ✓ Kendama database with default templates

#### Base Building
- ✓ GridSystem with isometric layout
- ✓ KendamaSlot for individual grid slots
- ✓ SecurityGate with timer and access control
- ✓ BaseManager integrating all base components

#### Firebase Database Schema
- ✓ Complete database structure designed
- ✓ Database operations implemented (CRUD for users, kendamas, servers)

### In Progress
- Creating UI components for authentication
- Creating shop and inventory managers

### Pending
- Rebirth system implementation
- Firebase Cloud Functions
- Multiplayer synchronization
- Theft mechanics
- Admin systems
- Events system
- Unity scenes creation
- iOS build and TestFlight deployment

### Files Created (20+)
1. `/unity-client/Assets/Scripts/Firebase/FirebaseManager.cs`
2. `/unity-client/Assets/Scripts/Firebase/AuthManager.cs`
3. `/unity-client/Assets/Scripts/Firebase/DatabaseManager.cs`
4. `/unity-client/Assets/Scripts/Core/GameManager.cs`
5. `/unity-client/Assets/Scripts/Core/SceneController.cs`
6. `/unity-client/Assets/Scripts/Player/PlayerData.cs`
7. `/unity-client/Assets/Scripts/Player/PlayerController.cs`
8. `/unity-client/Assets/Scripts/Economy/CurrencyManager.cs`
9. `/unity-client/Assets/Scripts/Economy/IncomeCalculator.cs`
10. `/unity-client/Assets/Scripts/Kendama/KendamaData.cs`
11. `/unity-client/Assets/Scripts/Kendama/KendamaDatabase.cs`
12. `/unity-client/Assets/Scripts/Base/GridSystem.cs`
13. `/unity-client/Assets/Scripts/Base/KendamaSlot.cs`
14. `/unity-client/Assets/Scripts/Base/SecurityGate.cs`
15. `/unity-client/Assets/Scripts/Base/BaseManager.cs`
16. `/README.md`
17. `/implementation_plan_001.md`

---

## Technology Stack

### Frontend
- **Engine**: Unity 2022 LTS (or latest stable)
- **Language**: C#
- **View**: 3D Isometric
- **Platform**: iOS (TestFlight for testing)

### Backend
- **BaaS**: Firebase
  - **Authentication**: Firebase Auth (Email/Password)
  - **Database**: Firebase Realtime Database
  - **Functions**: Cloud Functions for Node.js (TypeScript)
  - **Storage**: Firebase Storage (for assets if needed)

### Additional Tools
- **Version Control**: Git
- **3D Modeling**: Blender (for custom kendama models) or Unity Asset Store
- **UI**: Unity UI Toolkit / Canvas

## Project Structure

```
steal-a-kendama/
├── unity-client/                      # Unity project root
│   ├── Assets/
│   │   ├── Scenes/
│   │   │   ├── MainMenu.unity        # Main menu scene
│   │   │   ├── ServerLobby.unity     # Server selection
│   │   │   ├── PlayerBase.unity      # Player's base
│   │   │   └── GameWorld.unity       # Main game world
│   │   ├── Scripts/
│   │   │   ├── Core/
│   │   │   │   ├── GameManager.cs
│   │   │   │   ├── NetworkManager.cs
│   │   │   │   └── SceneController.cs
│   │   │   ├── Player/
│   │   │   │   ├── PlayerController.cs
│   │   │   │   ├── PlayerData.cs
│   │   │   │   └── PlayerInventory.cs
│   │   │   ├── Base/
│   │   │   │   ├── BaseManager.cs
│   │   │   │   ├── GridSystem.cs
│   │   │   │   ├── SecurityGate.cs
│   │   │   │   └── KendamaSlot.cs
│   │   │   ├── Economy/
│   │   │   │   ├── CurrencyManager.cs
│   │   │   │   ├── IncomeCalculator.cs
│   │   │   │   └── ShopManager.cs
│   │   │   ├── Kendama/
│   │   │   │   ├── KendamaData.cs
│   │   │   │   ├── KendamaDatabase.cs
│   │   │   │   └── KendamaRarity.cs
│   │   │   ├── Multiplayer/
│   │   │   │   ├── ServerManager.cs
│   │   │   │   ├── ServerLobby.cs
│   │   │   │   ├── PlayerSync.cs
│   │   │   │   └── TheftSystem.cs
│   │   │   ├── Admin/
│   │   │   │   ├── AdminPanel.cs
│   │   │   │   ├── RoleManager.cs
│   │   │   │   └── EventManager.cs
│   │   │   ├── Rebirth/
│   │   │   │   ├── RebirthManager.cs
│   │   │   │   └── RebirthUI.cs
│   │   │   ├── UI/
│   │   │   │   ├── MainMenuUI.cs
│   │   │   │   ├── ShopUI.cs
│   │   │   │   ├── InventoryUI.cs
│   │   │   │   ├── AdminUI.cs
│   │   │   │   └── HUD.cs
│   │   │   └── Firebase/
│   │   │       ├── FirebaseManager.cs
│   │   │       ├── AuthManager.cs
│   │   │       └── DatabaseManager.cs
│   │   ├── Prefabs/
│   │   │   ├── Player/
│   │   │   │   ├── PlayerCharacter.prefab
│   │   │   │   ├── OwnerSkin.prefab
│   │   │   │   └── SuperAdminSkin.prefab
│   │   │   ├── Kendama/
│   │   │   │   ├── Rare/              # No-brand kendamas
│   │   │   │   ├── Special/           # Branded kendamas
│   │   │   │   └── OG/                # Gold, Silver, Bronze
│   │   │   ├── Base/
│   │   │   │   ├── BaseGrid.prefab
│   │   │   │   ├── SecurityGate.prefab
│   │   │   │   └── KendamaSlot.prefab
│   │   │   └── UI/
│   │   │       ├── ShopPanel.prefab
│   │   │       ├── InventoryPanel.prefab
│   │   │       └── AdminPanel.prefab
│   │   ├── Models/                    # 3D models
│   │   │   ├── Kendamas/
│   │   │   ├── Base/
│   │   │   └── Environment/
│   │   ├── Materials/
│   │   │   ├── Kendama/
│   │   │   ├── Base/
│   │   │   └── Events/                # Event-themed materials
│   │   ├── Textures/
│   │   ├── Audio/
│   │   │   ├── SFX/
│   │   │   └── Music/
│   │   └── Resources/
│   │       └── KendamaData/           # ScriptableObjects for kendamas
│   ├── Packages/
│   └── ProjectSettings/
├── firebase/
│   ├── functions/
│   │   ├── src/
│   │   │   ├── index.ts
│   │   │   ├── income.ts              # Passive income calculations
│   │   │   ├── servers.ts             # Server management
│   │   │   └── admin.ts               # Admin operations
│   │   ├── package.json
│   │   └── tsconfig.json
│   ├── database.rules.json            # Realtime Database security rules
│   └── firebase.json
├── docs/
│   ├── architecture.md
│   ├── firebase-setup.md
│   ├── unity-setup.md
│   └── deployment.md
└── README.md
```

## Firebase Database Schema

### Realtime Database Structure

```json
{
  "users": {
    "{userId}": {
      "profile": {
        "username": "string",
        "email": "string",
        "createdAt": "timestamp",
        "lastLogin": "timestamp"
      },
      "gameData": {
        "coins": "number (can be very large)",
        "rebirthCount": "number (0-20 for admins, unlimited for players)",
        "currentServerId": "string or null",
        "role": "player|admin|superadmin|owner"
      },
      "inventory": {
        "{kendamaId}": {
          "rarity": "rare|special|og",
          "brand": "string (none|krom|sweets|europa|usa|tera|X)",
          "type": "string (gold|silver|bronze for OG)",
          "acquiredAt": "timestamp",
          "placedInSlot": "number or null"
        }
      },
      "base": {
        "gridSize": "number (starts at 10, increases with rebirth)",
        "kendamaPositions": {
          "0": "kendamaId or null",
          "1": "kendamaId or null",
          "...": "..."
        },
        "securityGate": {
          "isActive": "boolean",
          "timerSeconds": "number (60 + rebirthCount * 10)",
          "activatedAt": "timestamp or null"
        }
      },
      "stats": {
        "kendasmasStolen": "number",
        "kendasmasLost": "number",
        "totalIncomeEarned": "number"
      }
    }
  },
  "servers": {
    "{serverId}": {
      "info": {
        "type": "public|private",
        "ownerId": "string (userId) or null for public",
        "createdAt": "timestamp",
        "maxPlayers": "number (6 for public, custom for private)",
        "currentEvent": "none|taco|christmas|horror"
      },
      "players": {
        "{userId}": {
          "joinedAt": "timestamp",
          "isOnline": "boolean",
          "position": {
            "x": "number",
            "y": "number",
            "z": "number"
          }
        }
      },
      "allowedPlayers": {
        "{userId}": "boolean (for private servers - friend list)"
      }
    }
  },
  "shop": {
    "kendamas": {
      "{kendamaId}": {
        "rarity": "rare|special|og",
        "brand": "string",
        "type": "string",
        "price": "number",
        "stock": "number (null = infinite)",
        "incomePerSecond": "number"
      }
    },
    "lastRestockTime": "timestamp"
  },
  "globalSettings": {
    "activeEvent": "none|taco|christmas|horror",
    "eventStartedAt": "timestamp or null",
    "maxRebirthForAdmins": 20
  },
  "adminRoles": {
    "owners": {
      "{userId}": {
        "assignedAt": "timestamp",
        "superAdminFriend": "userId or null"
      }
    },
    "superAdmins": {
      "{userId}": {
        "assignedBy": "userId (owner)",
        "assignedAt": "timestamp"
      }
    },
    "admins": {
      "{userId}": {
        "subscriptionStatus": "active|inactive (stubbed during dev)",
        "subscriptionStartDate": "timestamp",
        "subscriptionEndDate": "timestamp"
      }
    }
  }
}
```

## Implementation Phases

### Phase 1: Core Setup & Authentication (Week 1)

**Goals:**
- Set up Unity project
- Integrate Firebase SDK
- Implement user authentication
- Create basic scene structure
- Set up isometric camera

**Tasks:**
1. Create new Unity project (3D template)
2. Configure iOS build settings
3. Install Firebase SDK for Unity
4. Create Firebase project in console
5. Implement `FirebaseManager.cs` - singleton for Firebase initialization
6. Implement `AuthManager.cs`:
   - Email/password registration
   - Login/logout
   - Session persistence
7. Create `MainMenu` scene with:
   - Login UI
   - Registration UI
   - Error handling
8. Set up basic isometric camera controller
9. Create `GameManager.cs` - core game state management

**Deliverables:**
- Working login/registration system
- Firebase connection established
- Basic scene navigation

---

### Phase 2: Base Building & Grid System (Week 2)

**Goals:**
- Create player base with grid system
- Implement kendama placement
- Build security gate mechanics
- Add basic player movement

**Tasks:**
1. Create `PlayerBase` scene
2. Implement `GridSystem.cs`:
   - Dynamic grid creation (starts with 10 slots)
   - Slot highlighting/selection
   - Grid expansion logic
3. Implement `KendamaSlot.cs`:
   - Visual representation of slot
   - Occupied/empty states
   - Kendama display
4. Implement `SecurityGate.cs`:
   - Visual gate models
   - Timer countdown
   - Access control logic
   - Manual activation button
5. Implement `BaseManager.cs`:
   - Load base from Firebase
   - Save base changes
   - Sync gate status
6. Create basic player character model/prefab
7. Implement `PlayerController.cs`:
   - Isometric movement (WASD or touch)
   - Interaction with slots and gates
8. Design and model basic 3D base environment

**Deliverables:**
- Functional base with grid system
- Working security gates
- Player can move and interact with base

---

### Phase 3: Economy & Kendama System (Week 2-3)

**Goals:**
- Implement all kendama types and rarities
- Create passive income system
- Build shop functionality
- Display large numbers properly

**Tasks:**
1. Create `KendamaData.cs` ScriptableObject:
   - Rarity enum (Rare, Special, OG)
   - Brand/type properties
   - Income per second
   - Price
   - 3D model reference
2. Create kendama database with all types:
   - **Rare**: No-brand (567 coins, 299/sec income)
   - **Special**: Krom, Sweets, Europa, USA, Tera, X (10B coins, 2B/sec income)
   - **OG**: Gold, Silver, Bronze (1,000,000T coins, 1T/sec income)
3. Implement `CurrencyManager.cs`:
   - Track player coins
   - Large number formatting (K, M, B, T notation)
   - Add/subtract operations
4. Implement `IncomeCalculator.cs`:
   - Calculate total income from all placed kendamas
   - Real-time income accumulation
   - Background income (when offline)
5. Implement `ShopManager.cs`:
   - Load shop inventory from Firebase
   - Purchase transactions
   - Stock management
   - Validation (sufficient funds, stock available)
6. Create `ShopUI.cs`:
   - Display available kendamas
   - Filter by rarity
   - Purchase button
   - Stock indicators
7. Implement `PlayerInventory.cs`:
   - Manage owned kendamas
   - Place/remove from grid
   - Inventory UI
8. Create 3D models for all kendama types (or use placeholders)
9. Set up passive income update loop (every second)

**Deliverables:**
- Complete kendama system with all rarities
- Working shop with purchases
- Passive income generation
- Inventory management

---

### Phase 4: Rebirth System (Week 3)

**Goals:**
- Implement rebirth mechanics
- Grid expansion on rebirth
- Gate timer extension
- Rebirth UI and validation

**Tasks:**
1. Implement `RebirthManager.cs`:
   - Check rebirth requirements (1T coins + 1 kendama)
   - Process rebirth:
     - Reset coins to 750
     - Remove all kendamas
     - Increment rebirth count
     - Expand grid (+slots per rebirth)
     - Extend gate timer (+10 seconds)
   - Max rebirth limits (20 for admins)
2. Create `RebirthUI.cs`:
   - Display rebirth count
   - Show requirements
   - Rebirth button
   - Confirmation dialog
   - Progress indicator
3. Update `GridSystem.cs`:
   - Handle grid expansion
   - Save/load expanded grid
4. Update `SecurityGate.cs`:
   - Calculate timer based on rebirth count
   - Update timer UI
5. Add rebirth particle effects/animation
6. Track rebirth stats in Firebase

**Deliverables:**
- Fully functional rebirth system
- Grid expansion working
- Gate timer scaling correctly

---

### Phase 5: Multiplayer & Server System (Week 4)

**Goals:**
- Create server lobby system
- Implement public servers (6 players)
- Implement private servers
- Real-time player synchronization

**Tasks:**
1. Create `ServerLobby` scene
2. Implement `ServerManager.cs`:
   - List available servers
   - Create new server
   - Join server
   - Leave server
   - Server capacity management
3. Create public server matchmaking:
   - Auto-create servers when full
   - Display server player count
   - Quick join option
4. Create private server system:
   - Owner can create private server
   - Invite system (add friend UIDs)
   - Access control
5. Implement `PlayerSync.cs`:
   - Sync player position in real-time
   - Sync player actions
   - Handle player join/leave
   - Display other players in world
6. Create `GameWorld` scene:
   - Multiple player bases visible
   - Navigation between bases
   - Minimap showing all players
7. Implement server lobby UI:
   - Server list
   - Create server button
   - Server details panel
   - Join/leave buttons
8. Firebase listeners for real-time updates:
   - Player positions
   - Server state changes
   - Player online status
9. Handle disconnections gracefully

**Deliverables:**
- Working server lobby
- Public servers with 6-player capacity
- Private server creation
- Real-time multiplayer synchronization

---

### Phase 6: Stealing Mechanics (Week 4-5)

**Goals:**
- Implement theft system
- Gate-based security
- Theft validation
- Notifications

**Tasks:**
1. Implement `TheftSystem.cs`:
   - Detect when player enters another's base
   - Check gate status
   - Check owner/super admin status
   - Execute theft transaction
2. Create theft interaction:
   - UI prompt when near kendama slot
   - Steal button
   - Success/failure feedback
3. Implement security validation:
   - Gates active = no theft (except owner/super admin)
   - Gates inactive = theft possible
   - Rate limiting (prevent spam)
4. Server-side validation (Cloud Function):
   - Verify gate status
   - Verify kendama exists
   - Verify thief is in same server
   - Transfer kendama atomically
5. Create theft notifications:
   - Alert victim when kendama stolen
   - Show thief identity
   - Update inventory in real-time
6. Add theft animations/effects
7. Update stats (kendasmasStolen, kendasmasLost)
8. Create theft history log

**Deliverables:**
- Working theft mechanics
- Security gates prevent theft when active
- Real-time theft notifications
- Server-validated transactions

---

### Phase 7: Admin Systems (Week 5)

**Goals:**
- Implement owner admin panel
- Implement super admin role
- Implement regular admin features
- Custom skins for admins

**Tasks:**
1. Implement `RoleManager.cs`:
   - Assign/revoke roles
   - Check role permissions
   - Validate role-specific actions
2. Create owner admin features:
   - Set player rebirth count (max 20)
   - Set player coin amount
   - Spawn any kendama in own base
   - Set global events
   - Assign super admin to one friend
3. Create super admin features:
   - Same as owner (except can't assign super admin)
4. Create regular admin features:
   - Set own rebirth count (max 20)
   - Set own coin amount
5. Implement `AdminUI.cs`:
   - Admin panel button (only visible to admins)
   - Owner-specific controls
   - Super admin controls
   - Regular admin controls
   - Player selection dropdown
   - Input fields for values
6. Create custom player skins:
   - Owner skin (unique appearance)
   - Super admin skin (unique appearance)
   - Default player skin
7. Apply skins based on role
8. Cloud Functions for admin actions:
   - Validate admin permissions
   - Execute admin commands
   - Log admin actions
9. Admin action history/audit log

**Deliverables:**
- Complete admin system with all roles
- Working admin panels
- Custom skins for owner and super admin
- Server-validated admin actions

---

### Phase 8: Events System (Week 6)

**Goals:**
- Implement 3 event types
- Global event broadcasting
- Event-themed UI/visuals
- Event management by owner

**Tasks:**
1. Implement `EventManager.cs`:
   - Set active event
   - Broadcast event to all servers
   - Apply event theme
   - Reset event
2. Create event types:
   - **Taco Event**: Theme and visuals
   - **Christmas Event**: Theme and visuals
   - **Horror Event**: Theme and visuals
3. Design event-specific assets:
   - Background changes
   - UI theme changes
   - Special effects
   - Music/sound changes
4. Implement event activation:
   - Owner can set event via admin panel
   - Event applies to ALL servers globally
   - Event persists until changed
5. Create event UI indicators:
   - Show current event in HUD
   - Event announcement popup
   - Event icon/banner
6. Firebase global event sync:
   - Listen to globalSettings/activeEvent
   - Update all clients in real-time
7. Event-specific gameplay modifiers (optional):
   - Bonus income during events
   - Special event kendamas
   - Event-themed decorations

**Deliverables:**
- 3 working events with unique themes
- Global event synchronization
- Owner can set events via admin panel
- Visual changes applied to all clients

---

### Phase 9: Polish & iOS Build (Week 6-7)

**Goals:**
- UI/UX polish
- Performance optimization
- Bug fixes
- iOS build and TestFlight deployment

**Tasks:**
1. UI/UX improvements:
   - Consistent design language
   - Smooth transitions
   - Loading screens
   - Error messages
   - Tooltips and help text
2. Visual polish:
   - Improve 3D models
   - Better materials/textures
   - Particle effects
   - Animations
   - Lighting
3. Audio:
   - Background music
   - UI sound effects
   - Theft/action sounds
   - Event-specific music
4. Performance optimization:
   - Object pooling for kendamas
   - Optimize Firebase queries
   - Reduce draw calls
   - LOD for 3D models
   - Mobile performance profiling
5. Bug fixing:
   - Test all features
   - Fix edge cases
   - Handle network errors
   - Prevent exploits
6. iOS build configuration:
   - Set bundle identifier
   - Configure signing
   - Set app icons
   - Set splash screen
   - Configure permissions
7. Build for iOS:
   - Create Xcode project
   - Test on device
   - Fix iOS-specific issues
8. TestFlight setup:
   - Create App Store Connect entry
   - Upload build
   - Configure TestFlight
   - Invite testers
9. Documentation:
   - User guide
   - Admin guide
   - Known issues
   - Future roadmap
10. Final testing:
    - Full playthrough
    - Multiplayer testing
    - Admin features testing
    - Event testing

**Deliverables:**
- Polished, playable game
- iOS build on TestFlight
- All features working
- Documentation complete

---

## Key Technical Considerations

### Performance
- Use object pooling for frequently instantiated objects
- Optimize Firebase listeners (limit to active data only)
- Use Firebase Cloud Functions for expensive computations
- Implement LOD (Level of Detail) for 3D models
- Profile regularly on actual iOS devices

### Security
- All critical transactions validated server-side
- Firebase Security Rules properly configured
- Admin actions verified via Cloud Functions
- Prevent client-side cheating (coins, kendamas, rebirth)
- Rate limiting on theft attempts

### Scalability
- Firebase Realtime Database can handle thousands of concurrent users
- Use database indexing for queries
- Partition data properly (users, servers, shop)
- Consider Firebase Analytics for usage metrics
- Plan for future migration if needed (Firestore, custom backend)

### Offline Support
- Cache player data locally
- Queue actions when offline
- Sync when connection restored
- Calculate offline income on reconnect

### Monetization (Stubbed for Development)
- Private server subscription ($50/month) - UI only, no payment
- Regular admin subscription (€150/month) - UI only, no payment
- Future: Integrate App Store In-App Purchases
- Future: Implement subscription management

---

## Development Environment Setup

### Required Tools
1. **Unity Hub** - Install Unity 2022 LTS
2. **Visual Studio** or **VS Code** - C# IDE
3. **Xcode** - For iOS builds (Mac required)
4. **Firebase Console** - Create project
5. **Git** - Version control
6. **Blender** (optional) - 3D modeling

### Firebase Setup Steps
1. Create Firebase project at console.firebase.google.com
2. Add iOS app to project
3. Download `GoogleService-Info.plist`
4. Enable Authentication (Email/Password)
5. Create Realtime Database
6. Deploy security rules
7. Initialize Cloud Functions

### Unity Configuration
1. Create new Unity project (3D template)
2. Set build target to iOS
3. Import Firebase SDK for Unity
4. Add `GoogleService-Info.plist` to Assets
5. Configure signing in Build Settings
6. Set bundle identifier

---

## Testing Strategy

### Unit Tests
- Test currency calculations
- Test kendama data structures
- Test rebirth logic
- Test grid system

### Integration Tests
- Test Firebase read/write operations
- Test authentication flow
- Test server join/leave
- Test theft transactions

### Multiplayer Tests
- Test with 2+ devices
- Test server capacity limits
- Test real-time synchronization
- Test network interruptions

### iOS Device Testing
- Test on actual iPhone/iPad
- Test touch controls
- Test performance
- Test memory usage
- Test battery consumption

---

## Timeline Summary

| Phase | Duration | Focus |
|-------|----------|-------|
| Phase 1 | Week 1 | Setup & Auth |
| Phase 2 | Week 2 | Base & Grid |
| Phase 3 | Week 2-3 | Economy & Shop |
| Phase 4 | Week 3 | Rebirth |
| Phase 5 | Week 4 | Multiplayer |
| Phase 6 | Week 4-5 | Stealing |
| Phase 7 | Week 5 | Admin |
| Phase 8 | Week 6 | Events |
| Phase 9 | Week 6-7 | Polish & Build |

**Total Estimated Time**: 6-7 weeks for full implementation

---

## Future Enhancements (Post-MVP)

1. **Payment Integration**
   - App Store In-App Purchases
   - Subscription management
   - Receipt validation

2. **Additional Features**
   - Chat system
   - Friends list
   - Leaderboards
   - Achievements
   - Daily rewards
   - Trading system

3. **Content Updates**
   - More kendama types
   - More events
   - Seasonal content
   - Limited edition items

4. **Platform Expansion**
   - Android build
   - Tablet optimization
   - Cross-platform play

5. **Analytics & Monitoring**
   - Player behavior tracking
   - Revenue analytics
   - Crash reporting
   - Performance monitoring

---

## Resources & Documentation

### Unity Resources
- Unity Documentation: https://docs.unity3d.com/
- Unity Learn: https://learn.unity.com/
- Unity Asset Store: https://assetstore.unity.com/

### Firebase Resources
- Firebase Unity SDK: https://firebase.google.com/docs/unity/setup
- Firebase Realtime Database: https://firebase.google.com/docs/database
- Firebase Cloud Functions: https://firebase.google.com/docs/functions

### iOS Development
- Apple Developer: https://developer.apple.com/
- TestFlight Guide: https://developer.apple.com/testflight/
- App Store Connect: https://appstoreconnect.apple.com/

### Learning Resources
- Unity C# Scripting: https://learn.unity.com/project/beginner-gameplay-scripting
- Firebase with Unity: https://firebase.google.com/codelabs/firebase-unity
- Isometric Games in Unity: Various YouTube tutorials

---

## Risk Mitigation

### Technical Risks
- **Firebase costs**: Monitor usage, set budget alerts
- **iOS build issues**: Test early and often
- **Performance on mobile**: Profile and optimize continuously
- **Multiplayer sync issues**: Implement robust error handling

### Project Risks
- **Scope creep**: Stick to phase plan, defer nice-to-haves
- **Learning curve**: Budget extra time for unfamiliar tech
- **Testing limitations**: Use TestFlight beta testers early
- **Third-party dependencies**: Pin SDK versions, have rollback plan

---

## Success Criteria

### MVP Completion
- [ ] All 9 phases complete
- [ ] All features from spec implemented
- [ ] Game playable on iOS via TestFlight
- [ ] No critical bugs
- [ ] Multiplayer working smoothly
- [ ] Performance acceptable on target devices

### Quality Metrics
- **Performance**: 30+ FPS on iPhone 11 or newer
- **Load Time**: < 5 seconds to main menu
- **Network Latency**: < 200ms for theft actions
- **Stability**: No crashes in 30-minute play session
- **Usability**: New player can understand core mechanics in < 5 minutes

---

## Contact & Support

For implementation questions or issues during development:
1. Unity Forums: https://forum.unity.com/
2. Firebase Support: https://firebase.google.com/support
3. Stack Overflow: Tag questions with `unity3d`, `firebase`, `c#`

---

**Document Version**: 1.0
**Created**: 2025-12-21
**Last Updated**: 2025-12-21
