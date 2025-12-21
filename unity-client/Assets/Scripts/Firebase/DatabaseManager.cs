using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Firebase.Database;
using Firebase.Extensions;

namespace StealAKendama.Firebase
{
    /// <summary>
    /// Manages all Firebase Realtime Database operations
    /// </summary>
    public class DatabaseManager : MonoBehaviour
    {
        public static DatabaseManager Instance { get; private set; }

        private DatabaseReference _dbRef;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            if (FirebaseManager.Instance.IsInitialized)
            {
                Initialize();
            }
            else
            {
                FirebaseManager.Instance.OnFirebaseInitialized += Initialize;
            }
        }

        private void Initialize()
        {
            _dbRef = FirebaseManager.Instance.DatabaseRef;
        }

        #region User Management

        /// <summary>
        /// Initialize new user data in database
        /// </summary>
        public Task InitializeNewUser(string userId, string email)
        {
            var userData = new Dictionary<string, object>
            {
                ["profile/username"] = email.Split('@')[0],
                ["profile/email"] = email,
                ["profile/createdAt"] = ServerValue.Timestamp,
                ["profile/lastLogin"] = ServerValue.Timestamp,
                ["gameData/coins"] = 750.0, // Starting coins
                ["gameData/rebirthCount"] = 0,
                ["gameData/currentServerId"] = null,
                ["gameData/role"] = "player",
                ["base/gridSize"] = 10, // Starting grid size
                ["base/securityGate/isActive"] = false,
                ["base/securityGate/timerSeconds"] = 60,
                ["base/securityGate/activatedAt"] = null,
                ["stats/kendasmasStolen"] = 0,
                ["stats/kendasmasLost"] = 0,
                ["stats/totalIncomeEarned"] = 0.0
            };

            return FirebaseManager.Instance.GetUserRef(userId).UpdateChildrenAsync(userData);
        }

        /// <summary>
        /// Update last login timestamp
        /// </summary>
        public Task UpdateLastLogin(string userId)
        {
            return FirebaseManager.Instance.GetUserRef(userId)
                .Child("profile")
                .Child("lastLogin")
                .SetValueAsync(ServerValue.Timestamp);
        }

        /// <summary>
        /// Get user profile data
        /// </summary>
        public Task<DataSnapshot> GetUserProfile(string userId)
        {
            return FirebaseManager.Instance.GetUserRef(userId)
                .Child("profile")
                .GetValueAsync();
        }

        /// <summary>
        /// Get user game data
        /// </summary>
        public Task<DataSnapshot> GetUserGameData(string userId)
        {
            return FirebaseManager.Instance.GetUserRef(userId)
                .Child("gameData")
                .GetValueAsync();
        }

        /// <summary>
        /// Get user inventory
        /// </summary>
        public Task<DataSnapshot> GetUserInventory(string userId)
        {
            return FirebaseManager.Instance.GetUserRef(userId)
                .Child("inventory")
                .GetValueAsync();
        }

        /// <summary>
        /// Get user base data
        /// </summary>
        public Task<DataSnapshot> GetUserBase(string userId)
        {
            return FirebaseManager.Instance.GetUserRef(userId)
                .Child("base")
                .GetValueAsync();
        }

        /// <summary>
        /// Update user coins
        /// </summary>
        public Task UpdateUserCoins(string userId, double coins)
        {
            return FirebaseManager.Instance.GetUserRef(userId)
                .Child("gameData")
                .Child("coins")
                .SetValueAsync(coins);
        }

        /// <summary>
        /// Add coins to user (transaction)
        /// </summary>
        public Task AddCoins(string userId, double amount)
        {
            var userCoinsRef = FirebaseManager.Instance.GetUserRef(userId)
                .Child("gameData")
                .Child("coins");

            return userCoinsRef.RunTransaction(data =>
            {
                if (data.Value == null)
                {
                    data.Value = amount;
                }
                else
                {
                    double currentCoins = Convert.ToDouble(data.Value);
                    data.Value = currentCoins + amount;
                }
                return TransactionResult.Success(data);
            });
        }

        /// <summary>
        /// Subscribe to user data changes
        /// </summary>
        public void SubscribeToUserData(string userId, EventHandler<ValueChangedEventArgs> callback)
        {
            FirebaseManager.Instance.GetUserRef(userId).ValueChanged += callback;
        }

        /// <summary>
        /// Unsubscribe from user data changes
        /// </summary>
        public void UnsubscribeFromUserData(string userId, EventHandler<ValueChangedEventArgs> callback)
        {
            FirebaseManager.Instance.GetUserRef(userId).ValueChanged -= callback;
        }

        #endregion

        #region Kendama Management

        /// <summary>
        /// Add kendama to user inventory
        /// </summary>
        public Task AddKendamaToInventory(string userId, string kendamaId, Dictionary<string, object> kendamaData)
        {
            kendamaData["acquiredAt"] = ServerValue.Timestamp;
            kendamaData["placedInSlot"] = null;

            return FirebaseManager.Instance.GetUserRef(userId)
                .Child("inventory")
                .Child(kendamaId)
                .SetValueAsync(kendamaData);
        }

        /// <summary>
        /// Remove kendama from user inventory
        /// </summary>
        public Task RemoveKendamaFromInventory(string userId, string kendamaId)
        {
            return FirebaseManager.Instance.GetUserRef(userId)
                .Child("inventory")
                .Child(kendamaId)
                .RemoveValueAsync();
        }

        /// <summary>
        /// Place kendama in grid slot
        /// </summary>
        public Task PlaceKendamaInSlot(string userId, string kendamaId, int slotNumber)
        {
            var updates = new Dictionary<string, object>
            {
                [$"inventory/{kendamaId}/placedInSlot"] = slotNumber,
                [$"base/kendamaPositions/{slotNumber}"] = kendamaId
            };

            return FirebaseManager.Instance.GetUserRef(userId).UpdateChildrenAsync(updates);
        }

        /// <summary>
        /// Remove kendama from grid slot
        /// </summary>
        public Task RemoveKendamaFromSlot(string userId, string kendamaId, int slotNumber)
        {
            var updates = new Dictionary<string, object>
            {
                [$"inventory/{kendamaId}/placedInSlot"] = null,
                [$"base/kendamaPositions/{slotNumber}"] = null
            };

            return FirebaseManager.Instance.GetUserRef(userId).UpdateChildrenAsync(updates);
        }

        #endregion

        #region Server Management

        /// <summary>
        /// Create a new server
        /// </summary>
        public Task<string> CreateServer(bool isPrivate, string ownerId = null)
        {
            var tcs = new TaskCompletionSource<string>();
            var newServerRef = FirebaseManager.Instance.DatabaseRef.Child("servers").Push();

            var serverData = new Dictionary<string, object>
            {
                ["info/type"] = isPrivate ? "private" : "public",
                ["info/ownerId"] = ownerId,
                ["info/createdAt"] = ServerValue.Timestamp,
                ["info/maxPlayers"] = 6,
                ["info/currentEvent"] = "none"
            };

            newServerRef.UpdateChildrenAsync(serverData).ContinueWithOnMainThread(task =>
            {
                if (task.IsCompleted && !task.IsFaulted)
                {
                    tcs.SetResult(newServerRef.Key);
                }
                else
                {
                    tcs.SetException(task.Exception);
                }
            });

            return tcs.Task;
        }

        /// <summary>
        /// Get all public servers
        /// </summary>
        public Task<DataSnapshot> GetPublicServers()
        {
            return FirebaseManager.Instance.DatabaseRef
                .Child("servers")
                .OrderByChild("info/type")
                .EqualTo("public")
                .GetValueAsync();
        }

        /// <summary>
        /// Join a server
        /// </summary>
        public Task JoinServer(string serverId, string userId)
        {
            var playerData = new Dictionary<string, object>
            {
                ["joinedAt"] = ServerValue.Timestamp,
                ["isOnline"] = true,
                ["position/x"] = 0,
                ["position/y"] = 0,
                ["position/z"] = 0
            };

            var updates = new Dictionary<string, object>
            {
                [$"servers/{serverId}/players/{userId}"] = playerData,
                [$"users/{userId}/gameData/currentServerId"] = serverId
            };

            return _dbRef.UpdateChildrenAsync(updates);
        }

        /// <summary>
        /// Leave a server
        /// </summary>
        public Task LeaveServer(string serverId, string userId)
        {
            var updates = new Dictionary<string, object>
            {
                [$"servers/{serverId}/players/{userId}"] = null,
                [$"users/{userId}/gameData/currentServerId"] = null
            };

            return _dbRef.UpdateChildrenAsync(updates);
        }

        /// <summary>
        /// Subscribe to server data changes
        /// </summary>
        public void SubscribeToServerData(string serverId, EventHandler<ValueChangedEventArgs> callback)
        {
            FirebaseManager.Instance.GetServerRef(serverId).ValueChanged += callback;
        }

        /// <summary>
        /// Unsubscribe from server data changes
        /// </summary>
        public void UnsubscribeFromServerData(string serverId, EventHandler<ValueChangedEventArgs> callback)
        {
            FirebaseManager.Instance.GetServerRef(serverId).ValueChanged -= callback;
        }

        #endregion

        #region Shop Management

        /// <summary>
        /// Get shop inventory
        /// </summary>
        public Task<DataSnapshot> GetShopInventory()
        {
            return FirebaseManager.Instance.GetShopRef()
                .Child("kendamas")
                .GetValueAsync();
        }

        /// <summary>
        /// Purchase kendama from shop (transaction)
        /// </summary>
        public Task<bool> PurchaseKendama(string userId, string kendamaId, double price, Dictionary<string, object> kendamaData)
        {
            var tcs = new TaskCompletionSource<bool>();

            // First, check and deduct coins
            var userCoinsRef = FirebaseManager.Instance.GetUserRef(userId)
                .Child("gameData")
                .Child("coins");

            userCoinsRef.RunTransaction(data =>
            {
                if (data.Value == null)
                {
                    return TransactionResult.Abort();
                }

                double currentCoins = Convert.ToDouble(data.Value);
                if (currentCoins < price)
                {
                    return TransactionResult.Abort();
                }

                data.Value = currentCoins - price;
                return TransactionResult.Success(data);
            }).ContinueWithOnMainThread(task =>
            {
                if (task.Result.Success)
                {
                    // Coins deducted successfully, add kendama to inventory
                    var inventoryKendamaId = Guid.NewGuid().ToString();
                    AddKendamaToInventory(userId, inventoryKendamaId, kendamaData).ContinueWithOnMainThread(inventoryTask =>
                    {
                        tcs.SetResult(inventoryTask.IsCompleted && !inventoryTask.IsFaulted);
                    });
                }
                else
                {
                    tcs.SetResult(false);
                }
            });

            return tcs.Task;
        }

        #endregion

        #region Admin Operations

        /// <summary>
        /// Get user role
        /// </summary>
        public Task<DataSnapshot> GetUserRole(string userId)
        {
            return FirebaseManager.Instance.GetUserRef(userId)
                .Child("gameData")
                .Child("role")
                .GetValueAsync();
        }

        /// <summary>
        /// Set user role
        /// </summary>
        public Task SetUserRole(string userId, string role)
        {
            return FirebaseManager.Instance.GetUserRef(userId)
                .Child("gameData")
                .Child("role")
                .SetValueAsync(role);
        }

        /// <summary>
        /// Set global event
        /// </summary>
        public Task SetGlobalEvent(string eventType)
        {
            var updates = new Dictionary<string, object>
            {
                ["activeEvent"] = eventType,
                ["eventStartedAt"] = ServerValue.Timestamp
            };

            return FirebaseManager.Instance.GetGlobalSettingsRef().UpdateChildrenAsync(updates);
        }

        /// <summary>
        /// Get global settings
        /// </summary>
        public Task<DataSnapshot> GetGlobalSettings()
        {
            return FirebaseManager.Instance.GetGlobalSettingsRef().GetValueAsync();
        }

        #endregion
    }
}
