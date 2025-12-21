# Quick Start Guide - Steal a Kendama

## For Developers Resuming Work

### Project Status
✅ **Core C# scripts complete** (15 files, ~3,500 LOC)
⏳ **UI & Scenes needed** (next priority)
📱 **Target**: iOS via TestFlight

---

## File Structure

```
unity-client/Assets/Scripts/
├── Firebase/
│   ├── FirebaseManager.cs      - Firebase initialization
│   ├── AuthManager.cs           - User auth (register/login)
│   └── DatabaseManager.cs       - All DB operations
├── Core/
│   ├── GameManager.cs           - Game state machine
│   └── SceneController.cs       - Scene loading
├── Player/
│   ├── PlayerData.cs            - Player data structures
│   └── PlayerController.cs      - Movement & interaction
├── Economy/
│   ├── CurrencyManager.cs       - Coin operations
│   └── IncomeCalculator.cs      - Passive income
├── Kendama/
│   ├── KendamaData.cs           - Kendama ScriptableObject
│   └── KendamaDatabase.cs       - Kendama registry
└── Base/
    ├── GridSystem.cs            - Isometric grid
    ├── KendamaSlot.cs           - Individual slots
    ├── SecurityGate.cs          - Timer & access control
    └── BaseManager.cs           - Base coordinator
```

---

## Key Systems Overview

### 1. Firebase Integration
```csharp
// Access Firebase anywhere:
FirebaseManager.Instance.DatabaseRef
AuthManager.Instance.CurrentUser
DatabaseManager.Instance.GetUserGameData(userId)
```

### 2. Currency System
```csharp
// Manage coins:
CurrencyManager.Instance.AddCoins(1000);
CurrencyManager.Instance.TrySpendCoins(500);
string formatted = CurrencyManager.FormatCurrency(1000000); // "1M"
```

### 3. Income System
```csharp
// Passive income auto-calculates from placed kendamas
IncomeCalculator.Instance.TotalIncomePerSecond
// Updates every second automatically
```

### 4. Base Building
```csharp
// Manage base:
BaseManager.Instance.LoadPlayerBase(userId);
BaseManager.Instance.PlaceKendamaInSlot(kendamaId, slotNum);
BaseManager.Instance.ToggleSecurityGate();
```

---

## Game Flow

```
1. User opens app
   ↓
2. GameManager initializes → Firebase connects
   ↓
3. AuthManager checks login status
   ↓
4. If not logged in → MainMenu scene (login/register)
   ↓
5. If logged in → ServerLobby scene (select server)
   ↓
6. Join server → GameWorld scene
   ↓
7. Enter base → PlayerBase scene (grid + gate)
```

---

## Database Schema Quick Reference

### Users
```
users/{userId}/
  profile/
    username, email, createdAt, lastLogin
  gameData/
    coins, rebirthCount, currentServerId, role
  inventory/
    {kendamaId}/
      rarity, brand, type, incomePerSecond, placedInSlot
  base/
    gridSize
    kendamaPositions/{slotNum}: kendamaId
    securityGate/
      isActive, timerSeconds, activatedAt
  stats/
    kendasmasStolen, kendasmasLost, totalIncomeEarned
```

### Servers
```
servers/{serverId}/
  info/
    type (public/private), ownerId, maxPlayers, currentEvent
  players/
    {userId}/
      joinedAt, isOnline, position{x,y,z}
```

---

## Kendama Tiers

| Rarity | Type | Price | Income/sec | Stock |
|--------|------|-------|------------|-------|
| Rare | No-brand | 567 | 299 | ∞ |
| Special | Krom, Sweets, Europa, USA, Tera, X | 10B | 2B | 5 |
| OG | Gold, Silver, Bronze | 1Qt | 1T | 1 |

---

## Next Development Tasks

### Priority 1: UI (2-3 hours)
- [ ] MainMenuUI.cs - Login/register forms
- [ ] HUDUI.cs - Coins, income, rebirth count
- [ ] ShopUI.cs - Browse and buy kendamas
- [ ] InventoryUI.cs - View owned kendamas

### Priority 2: Shop & Inventory (2-3 hours)
- [ ] ShopManager.cs - Purchase logic
- [ ] PlayerInventory.cs - Manage owned kendamas
- [ ] Wire up UI → Manager connections

### Priority 3: Rebirth (3-4 hours)
- [ ] RebirthManager.cs - Handle rebirth logic
- [ ] RebirthUI.cs - Button + confirmation
- [ ] Grid expansion on rebirth
- [ ] Gate timer extension

### Priority 4: Unity Scenes (4-6 hours)
- [ ] MainMenu.unity - Login screen
- [ ] ServerLobby.unity - Server selection
- [ ] PlayerBase.unity - Base with grid + gate
- [ ] GameWorld.unity - Multiplayer world
- [ ] Set up cameras (isometric view)
- [ ] Place UI canvases
- [ ] Add managers to scenes

### Priority 5: Multiplayer (6-8 hours)
- [ ] ServerManager.cs - Create/join servers
- [ ] PlayerSync.cs - Real-time position
- [ ] Server lobby UI
- [ ] Player presence

### Priority 6: Theft & Admin (4-6 hours)
- [ ] TheftSystem.cs - Validate & execute
- [ ] AdminPanel.cs - Owner/admin UI
- [ ] Cloud Functions for validation

### Priority 7: Firebase Setup (1-2 hours)
- [ ] Create Firebase project
- [ ] Add iOS app
- [ ] Download GoogleService-Info.plist
- [ ] Enable Auth & Database
- [ ] Import Firebase SDK to Unity

### Priority 8: iOS Build (2-4 hours)
- [ ] Configure bundle ID
- [ ] Set signing certificate
- [ ] Build to Xcode
- [ ] Test in simulator
- [ ] Deploy to TestFlight

---

## Firebase Setup Steps

1. **Create Firebase Project**
   ```
   → console.firebase.google.com
   → Add project: "steal-a-kendama"
   → Disable Google Analytics (optional)
   ```

2. **Add iOS App**
   ```
   → Project Settings → Add app → iOS
   → Bundle ID: com.yourstudio.stealakendama
   → Download GoogleService-Info.plist
   → Place in: unity-client/Assets/
   ```

3. **Enable Auth**
   ```
   → Authentication → Get Started
   → Sign-in method → Email/Password → Enable
   ```

4. **Create Database**
   ```
   → Realtime Database → Create Database
   → Start in test mode (for development)
   → Location: Choose nearest region
   ```

5. **Install Unity SDK**
   ```
   → Download: https://firebase.google.com/download/unity
   → Import: FirebaseAuth.unitypackage
   → Import: FirebaseDatabase.unitypackage
   ```

---

## Unity Setup Steps

1. **Open Project**
   ```bash
   # Open Unity Hub
   # Add project: /path/to/sw/unity-client
   # Unity version: 2022.3 LTS
   ```

2. **Import Firebase SDK**
   - Download from firebase.google.com/download/unity
   - Import FirebaseAuth and FirebaseDatabase packages

3. **Add GoogleService-Info.plist**
   - Place in Assets/ folder
   - Unity should auto-detect it

4. **Create Scenes**
   - File → New Scene → Save as "MainMenu.unity"
   - Repeat for ServerLobby, PlayerBase, GameWorld

5. **Add Managers**
   - Create empty GameObject in each scene
   - Name it "Managers"
   - Add scripts: FirebaseManager, AuthManager, DatabaseManager, GameManager, etc.

---

## Running the Game (When Ready)

### Prerequisites
- ✅ Firebase project created
- ✅ iOS app added to Firebase
- ✅ GoogleService-Info.plist in Assets/
- ✅ Firebase SDK imported
- ✅ Scenes created
- ✅ Managers added to scenes

### Test in Unity Editor
1. Open MainMenu scene
2. Press Play
3. Register new account
4. Should transition to ServerLobby

### Test on iOS Simulator (macOS only)
1. File → Build Settings → iOS
2. Switch Platform
3. Build
4. Open in Xcode
5. Select simulator
6. Run

### Deploy to TestFlight
1. Build for iOS (Release mode)
2. Open in Xcode
3. Archive
4. Upload to App Store Connect
5. Submit for TestFlight review
6. Invite testers

---

## Common Issues & Solutions

### Firebase not connecting
- Check GoogleService-Info.plist is in Assets/
- Check internet connection
- Check Firebase project is active

### Scripts not compiling
- Check all using statements are correct
- Check Firebase SDK is imported
- Check Unity version is 2022.3 LTS

### Scenes not loading
- Check scene names in SceneController.cs match actual scene names
- Check scenes are added to Build Settings

---

## Useful Commands

```csharp
// Quick test in Unity Console:

// Check if Firebase is ready
Debug.Log(FirebaseManager.Instance.IsInitialized);

// Check current user
Debug.Log(AuthManager.Instance.CurrentUser?.Email);

// Check current coins
Debug.Log(CurrencyManager.Instance.CurrentCoins);

// Format large number
Debug.Log(CurrencyManager.FormatCurrency(1000000000)); // "1B"
```

---

## Resources

- [Full Implementation Plan](./implementation_plan_001.md)
- [Development Status](./DEVELOPMENT_STATUS.md)
- [Original Specification](./specs_steal_a_kendama.md)
- [Firebase Unity Docs](https://firebase.google.com/docs/unity/setup)
- [Unity Manual](https://docs.unity3d.com/Manual/index.html)

---

## Contact

For questions or issues, refer to:
- Implementation Plan for architecture details
- Development Status for current progress
- Code comments in each C# file

---

**Happy Coding! 🎮**
