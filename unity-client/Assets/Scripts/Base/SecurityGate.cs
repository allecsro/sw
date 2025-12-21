using System.Collections;
using UnityEngine;
using StealAKendama.Firebase;
using StealAKendama.Player;

namespace StealAKendama.Base
{
    /// <summary>
    /// Security gate system that prevents unauthorized base access
    /// </summary>
    public class SecurityGate : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private int baseTimerSeconds = 60;
        [SerializeField] private int bonusSecondsPerRebirth = 10;

        [Header("Visual")]
        [SerializeField] private GameObject gateVisual;
        [SerializeField] private Material activeGateMaterial;
        [SerializeField] private Material inactiveGateMaterial;

        private bool _isActive = false;
        private float _remainingTime = 0f;
        private int _totalTimerSeconds = 60;
        private Coroutine _timerCoroutine;

        private string _baseOwnerId;
        private int _ownerRebirthCount = 0;

        public bool IsActive => _isActive;
        public float RemainingTime => _remainingTime;
        public int TotalTimerSeconds => _totalTimerSeconds;

        public event System.Action<bool> OnGateStateChanged;
        public event System.Action<float> OnTimerUpdated;

        private void Start()
        {
            if (gateVisual == null)
            {
                // Create simple visual representation
                gateVisual = GameObject.CreatePrimitive(PrimitiveType.Cube);
                gateVisual.transform.SetParent(transform);
                gateVisual.transform.localPosition = Vector3.zero;
                gateVisual.transform.localScale = new Vector3(5, 3, 0.5f);
            }

            UpdateVisual();
        }

        /// <summary>
        /// Initialize gate for a specific base owner
        /// </summary>
        public void Initialize(string ownerId, int rebirthCount)
        {
            _baseOwnerId = ownerId;
            _ownerRebirthCount = rebirthCount;
            CalculateTotalTimer();
        }

        /// <summary>
        /// Calculate total timer based on rebirth count
        /// </summary>
        private void CalculateTotalTimer()
        {
            _totalTimerSeconds = baseTimerSeconds + (_ownerRebirthCount * bonusSecondsPerRebirth);
            Debug.Log($"SecurityGate: Total timer set to {_totalTimerSeconds} seconds (base: {baseTimerSeconds}, rebirths: {_ownerRebirthCount})");
        }

        /// <summary>
        /// Activate the security gate
        /// </summary>
        public void ActivateGate()
        {
            if (_isActive)
            {
                Debug.LogWarning("SecurityGate: Gate is already active");
                return;
            }

            _isActive = true;
            _remainingTime = _totalTimerSeconds;

            UpdateVisual();
            OnGateStateChanged?.Invoke(true);

            // Start countdown
            if (_timerCoroutine != null)
            {
                StopCoroutine(_timerCoroutine);
            }
            _timerCoroutine = StartCoroutine(GateTimer());

            // Sync to database
            SyncToDatabase();

            Debug.Log($"SecurityGate: Activated for {_totalTimerSeconds} seconds");
        }

        /// <summary>
        /// Deactivate the security gate
        /// </summary>
        public void DeactivateGate()
        {
            if (!_isActive)
            {
                Debug.LogWarning("SecurityGate: Gate is already inactive");
                return;
            }

            _isActive = false;
            _remainingTime = 0f;

            if (_timerCoroutine != null)
            {
                StopCoroutine(_timerCoroutine);
                _timerCoroutine = null;
            }

            UpdateVisual();
            OnGateStateChanged?.Invoke(false);

            // Sync to database
            SyncToDatabase();

            Debug.Log("SecurityGate: Deactivated");
        }

        /// <summary>
        /// Toggle gate state
        /// </summary>
        public void ToggleGate()
        {
            if (_isActive)
            {
                DeactivateGate();
            }
            else
            {
                ActivateGate();
            }
        }

        /// <summary>
        /// Gate countdown coroutine
        /// </summary>
        private IEnumerator GateTimer()
        {
            while (_remainingTime > 0)
            {
                yield return new WaitForSeconds(1f);
                _remainingTime -= 1f;
                OnTimerUpdated?.Invoke(_remainingTime);
            }

            // Timer expired
            DeactivateGate();
        }

        /// <summary>
        /// Check if a player can enter the base
        /// </summary>
        public bool CanPlayerEnter(string playerId, string playerRole)
        {
            // Owner and super admin can always enter
            if (playerRole == "owner" || playerRole == "superadmin")
            {
                return true;
            }

            // If gate is active, other players cannot enter
            if (_isActive)
            {
                return false;
            }

            // Gate inactive - anyone can enter
            return true;
        }

        /// <summary>
        /// Update visual based on gate state
        /// </summary>
        private void UpdateVisual()
        {
            if (gateVisual == null) return;

            var renderer = gateVisual.GetComponent<Renderer>();
            if (renderer != null)
            {
                if (_isActive)
                {
                    renderer.material.color = Color.red; // Active = red
                    gateVisual.SetActive(true);
                }
                else
                {
                    renderer.material.color = Color.green; // Inactive = green
                    gateVisual.SetActive(false); // Hide when inactive
                }
            }
        }

        /// <summary>
        /// Sync gate state to Firebase
        /// </summary>
        private async void SyncToDatabase()
        {
            if (string.IsNullOrEmpty(_baseOwnerId)) return;

            try
            {
                var gateRef = FirebaseManager.Instance.GetUserRef(_baseOwnerId)
                    .Child("base")
                    .Child("securityGate");

                var updates = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["isActive"] = _isActive,
                    ["timerSeconds"] = _totalTimerSeconds,
                    ["activatedAt"] = _isActive ? (object)Firebase.Database.ServerValue.Timestamp : null
                };

                await gateRef.UpdateChildrenAsync(updates);
                Debug.Log("SecurityGate: Synced to database");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"SecurityGate: Error syncing to database - {e.Message}");
            }
        }

        /// <summary>
        /// Load gate state from database
        /// </summary>
        public async void LoadFromDatabase(string ownerId)
        {
            _baseOwnerId = ownerId;

            try
            {
                var snapshot = await DatabaseManager.Instance.GetUserBase(ownerId);

                if (snapshot.Exists)
                {
                    var baseData = snapshot.Value as System.Collections.Generic.Dictionary<string, object>;
                    if (baseData != null && baseData.ContainsKey("securityGate"))
                    {
                        var gateData = baseData["securityGate"] as System.Collections.Generic.Dictionary<string, object>;
                        if (gateData != null)
                        {
                            if (gateData.ContainsKey("isActive"))
                                _isActive = (bool)gateData["isActive"];

                            if (gateData.ContainsKey("timerSeconds"))
                                _totalTimerSeconds = System.Convert.ToInt32(gateData["timerSeconds"]);

                            UpdateVisual();
                            OnGateStateChanged?.Invoke(_isActive);

                            Debug.Log($"SecurityGate: Loaded from database - Active: {_isActive}");
                        }
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"SecurityGate: Error loading from database - {e.Message}");
            }
        }

        /// <summary>
        /// Get formatted time remaining
        /// </summary>
        public string GetFormattedTimeRemaining()
        {
            int minutes = Mathf.FloorToInt(_remainingTime / 60);
            int seconds = Mathf.FloorToInt(_remainingTime % 60);
            return $"{minutes:00}:{seconds:00}";
        }

        private void OnDestroy()
        {
            if (_timerCoroutine != null)
            {
                StopCoroutine(_timerCoroutine);
            }
        }
    }
}
