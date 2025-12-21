using System;
using System.Threading.Tasks;
using UnityEngine;
using Firebase;
using Firebase.Database;
using Firebase.Extensions;

namespace StealAKendama.Firebase
{
    /// <summary>
    /// Singleton manager for Firebase initialization and core services
    /// </summary>
    public class FirebaseManager : MonoBehaviour
    {
        public static FirebaseManager Instance { get; private set; }

        public FirebaseApp App { get; private set; }
        public DatabaseReference DatabaseRef { get; private set; }
        public bool IsInitialized { get; private set; }

        public event Action OnFirebaseInitialized;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeFirebase();
        }

        private void InitializeFirebase()
        {
            FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
            {
                var dependencyStatus = task.Result;
                if (dependencyStatus == DependencyStatus.Available)
                {
                    App = FirebaseApp.DefaultInstance;
                    DatabaseRef = FirebaseDatabase.DefaultInstance.RootReference;
                    IsInitialized = true;

                    Debug.Log("Firebase initialized successfully");
                    OnFirebaseInitialized?.Invoke();
                }
                else
                {
                    Debug.LogError($"Could not resolve Firebase dependencies: {dependencyStatus}");
                    IsInitialized = false;
                }
            });
        }

        public DatabaseReference GetUserRef(string userId)
        {
            return DatabaseRef.Child("users").Child(userId);
        }

        public DatabaseReference GetServerRef(string serverId)
        {
            return DatabaseRef.Child("servers").Child(serverId);
        }

        public DatabaseReference GetShopRef()
        {
            return DatabaseRef.Child("shop");
        }

        public DatabaseReference GetGlobalSettingsRef()
        {
            return DatabaseRef.Child("globalSettings");
        }

        public DatabaseReference GetAdminRolesRef()
        {
            return DatabaseRef.Child("adminRoles");
        }
    }
}
