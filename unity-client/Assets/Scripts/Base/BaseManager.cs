using System.Collections.Generic;
using UnityEngine;
using StealAKendama.Firebase;
using StealAKendama.Player;

namespace StealAKendama.Base
{
    /// <summary>
    /// Manages player base including grid and security gate
    /// </summary>
    public class BaseManager : MonoBehaviour
    {
        public static BaseManager Instance { get; private set; }

        [Header("Components")]
        [SerializeField] private GridSystem gridSystem;
        [SerializeField] private SecurityGate securityGate;

        [Header("Settings")]
        [SerializeField] private bool isPlayerOwnBase = true;

        private string _baseOwnerId;
        private PlayerData _ownerData;

        public GridSystem Grid => gridSystem;
        public SecurityGate Gate => securityGate;
        public bool IsPlayerOwnBase => isPlayerOwnBase;
        public string BaseOwnerId => _baseOwnerId;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            // Get or create components
            if (gridSystem == null)
            {
                gridSystem = GetComponentInChildren<GridSystem>();
                if (gridSystem == null)
                {
                    GameObject gridObj = new GameObject("GridSystem");
                    gridObj.transform.SetParent(transform);
                    gridSystem = gridObj.AddComponent<GridSystem>();
                }
            }

            if (securityGate == null)
            {
                securityGate = GetComponentInChildren<SecurityGate>();
                if (securityGate == null)
                {
                    GameObject gateObj = new GameObject("SecurityGate");
                    gateObj.transform.SetParent(transform);
                    gateObj.transform.localPosition = new Vector3(0, 0, -10); // Position gate at entrance
                    securityGate = gateObj.AddComponent<SecurityGate>();
                }
            }

            // Subscribe to grid events
            if (gridSystem != null)
            {
                gridSystem.OnSlotClicked += HandleSlotClicked;
            }

            // Load player's own base by default
            if (isPlayerOwnBase && AuthManager.Instance.IsSignedIn)
            {
                LoadPlayerBase(AuthManager.Instance.UserId);
            }
        }

        /// <summary>
        /// Load and initialize a player's base
        /// </summary>
        public async void LoadPlayerBase(string ownerId)
        {
            _baseOwnerId = ownerId;
            isPlayerOwnBase = (ownerId == AuthManager.Instance.UserId);

            Debug.Log($"BaseManager: Loading base for {ownerId} (own base: {isPlayerOwnBase})");

            try
            {
                // Load base data from Firebase
                var baseSnapshot = await DatabaseManager.Instance.GetUserBase(ownerId);
                var gameDataSnapshot = await DatabaseManager.Instance.GetUserGameData(ownerId);

                if (baseSnapshot.Exists)
                {
                    var baseData = baseSnapshot.Value as Dictionary<string, object>;
                    if (baseData != null)
                    {
                        // Load grid size
                        int gridSize = 10; // Default
                        if (baseData.ContainsKey("gridSize"))
                        {
                            gridSize = System.Convert.ToInt32(baseData["gridSize"]);
                        }

                        gridSystem.InitializeGrid(gridSize);

                        // Load kendama positions
                        if (baseData.ContainsKey("kendamaPositions"))
                        {
                            var positions = baseData["kendamaPositions"] as Dictionary<string, object>;
                            if (positions != null)
                            {
                                var kendamaPositions = new Dictionary<int, string>();
                                foreach (var kvp in positions)
                                {
                                    if (int.TryParse(kvp.Key, out int slotNum) && kvp.Value != null)
                                    {
                                        kendamaPositions[slotNum] = kvp.Value.ToString();
                                    }
                                }

                                gridSystem.LoadKendamaPositions(kendamaPositions);
                            }
                        }

                        Debug.Log($"BaseManager: Loaded grid with size {gridSize}");
                    }
                }

                // Initialize security gate
                if (gameDataSnapshot.Exists)
                {
                    var gameData = gameDataSnapshot.Value as Dictionary<string, object>;
                    if (gameData != null)
                    {
                        int rebirthCount = 0;
                        if (gameData.ContainsKey("rebirthCount"))
                        {
                            rebirthCount = System.Convert.ToInt32(gameData["rebirthCount"]);
                        }

                        securityGate.Initialize(ownerId, rebirthCount);
                        securityGate.LoadFromDatabase(ownerId);
                    }
                }

                Debug.Log($"BaseManager: Base loaded successfully for {ownerId}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"BaseManager: Error loading base - {e.Message}");
            }
        }

        /// <summary>
        /// Handle grid slot click
        /// </summary>
        private void HandleSlotClicked(int slotNumber)
        {
            Debug.Log($"BaseManager: Slot {slotNumber} clicked");

            if (isPlayerOwnBase)
            {
                // Player's own base - allow interactions
                if (gridSystem.IsSlotOccupied(slotNumber))
                {
                    // Slot has kendama - show options (remove, info, etc.)
                    OnOccupiedSlotClicked(slotNumber);
                }
                else
                {
                    // Empty slot - show options (place kendama)
                    OnEmptySlotClicked(slotNumber);
                }
            }
            else
            {
                // Another player's base - attempt theft
                if (gridSystem.IsSlotOccupied(slotNumber))
                {
                    AttemptTheft(slotNumber);
                }
            }
        }

        /// <summary>
        /// Handle occupied slot click in own base
        /// </summary>
        private void OnOccupiedSlotClicked(int slotNumber)
        {
            string kendamaId = gridSystem.GetKendamaInSlot(slotNumber);
            Debug.Log($"BaseManager: Occupied slot clicked - Kendama: {kendamaId}");

            // TODO: Show UI menu with options:
            // - Remove kendama
            // - View kendama info
        }

        /// <summary>
        /// Handle empty slot click in own base
        /// </summary>
        private void OnEmptySlotClicked(int slotNumber)
        {
            Debug.Log($"BaseManager: Empty slot clicked - Slot: {slotNumber}");

            // TODO: Show UI menu with options:
            // - Place kendama from inventory
        }

        /// <summary>
        /// Attempt to steal kendama from another player
        /// </summary>
        private void AttemptTheft(int slotNumber)
        {
            Debug.Log($"BaseManager: Attempting theft from slot {slotNumber}");

            // Check if gate allows entry
            var currentUserId = AuthManager.Instance.UserId;
            var currentUserData = new PlayerData(); // TODO: Get actual player data

            if (!securityGate.CanPlayerEnter(currentUserId, currentUserData.GameData.Role))
            {
                Debug.LogWarning("BaseManager: Security gate is active - cannot steal");
                // TODO: Show UI message
                return;
            }

            // TODO: Implement theft logic
            // - Get kendama from slot
            // - Transfer to player's inventory
            // - Update stats
            // - Notify victim
        }

        /// <summary>
        /// Toggle security gate
        /// </summary>
        public void ToggleSecurityGate()
        {
            if (!isPlayerOwnBase)
            {
                Debug.LogWarning("BaseManager: Cannot toggle gate on another player's base");
                return;
            }

            securityGate.ToggleGate();
        }

        /// <summary>
        /// Place kendama in slot
        /// </summary>
        public async void PlaceKendamaInSlot(string kendamaId, int slotNumber)
        {
            if (!isPlayerOwnBase)
            {
                Debug.LogWarning("BaseManager: Cannot place kendama on another player's base");
                return;
            }

            if (gridSystem.PlaceKendamaInSlot(slotNumber, kendamaId))
            {
                // Update database
                try
                {
                    await DatabaseManager.Instance.PlaceKendamaInSlot(_baseOwnerId, kendamaId, slotNumber);
                    Debug.Log($"BaseManager: Placed kendama {kendamaId} in slot {slotNumber}");
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"BaseManager: Error placing kendama in database - {e.Message}");
                    // Rollback
                    gridSystem.RemoveKendamaFromSlot(slotNumber);
                }
            }
        }

        /// <summary>
        /// Remove kendama from slot
        /// </summary>
        public async void RemoveKendamaFromSlot(int slotNumber)
        {
            if (!isPlayerOwnBase)
            {
                Debug.LogWarning("BaseManager: Cannot remove kendama from another player's base");
                return;
            }

            string kendamaId = gridSystem.GetKendamaInSlot(slotNumber);
            if (string.IsNullOrEmpty(kendamaId))
            {
                Debug.LogWarning($"BaseManager: No kendama in slot {slotNumber}");
                return;
            }

            if (gridSystem.RemoveKendamaFromSlot(slotNumber))
            {
                // Update database
                try
                {
                    await DatabaseManager.Instance.RemoveKendamaFromSlot(_baseOwnerId, kendamaId, slotNumber);
                    Debug.Log($"BaseManager: Removed kendama {kendamaId} from slot {slotNumber}");
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"BaseManager: Error removing kendama from database - {e.Message}");
                    // Rollback
                    gridSystem.PlaceKendamaInSlot(slotNumber, kendamaId);
                }
            }
        }

        private void OnDestroy()
        {
            if (gridSystem != null)
            {
                gridSystem.OnSlotClicked -= HandleSlotClicked;
            }
        }
    }
}
