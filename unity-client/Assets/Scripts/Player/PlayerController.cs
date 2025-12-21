using UnityEngine;
using StealAKendama.Firebase;

namespace StealAKendama.Player
{
    /// <summary>
    /// Controls player movement and interactions
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float rotationSpeed = 10f;

        [Header("Camera")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private Vector3 cameraOffset = new Vector3(0, 10, -10);
        [SerializeField] private float cameraAngle = 45f;

        private CharacterController _characterController;
        private Vector3 _moveDirection;
        private PlayerData _playerData;

        public PlayerData Data => _playerData;
        public bool IsLocalPlayer { get; private set; }

        private void Awake()
        {
            _characterController = GetComponent<CharacterController>();
            _playerData = new PlayerData();
        }

        private void Start()
        {
            if (IsLocalPlayer)
            {
                SetupCamera();
                LoadPlayerData();
            }
        }

        public void Initialize(string userId, bool isLocal)
        {
            _playerData.UserId = userId;
            IsLocalPlayer = isLocal;

            if (isLocal)
            {
                LoadPlayerData();
            }
        }

        private void SetupCamera()
        {
            if (playerCamera == null)
            {
                playerCamera = Camera.main;
            }

            if (playerCamera != null)
            {
                playerCamera.transform.position = transform.position + cameraOffset;
                playerCamera.transform.rotation = Quaternion.Euler(cameraAngle, 0, 0);
                playerCamera.transform.SetParent(transform);
            }
        }

        private async void LoadPlayerData()
        {
            try
            {
                var snapshot = await DatabaseManager.Instance.GetUserGameData(_playerData.UserId);

                if (snapshot.Exists)
                {
                    var data = snapshot.Value as System.Collections.Generic.Dictionary<string, object>;
                    if (data != null)
                    {
                        if (data.ContainsKey("coins"))
                            _playerData.GameData.Coins = System.Convert.ToDouble(data["coins"]);
                        if (data.ContainsKey("rebirthCount"))
                            _playerData.GameData.RebirthCount = System.Convert.ToInt32(data["rebirthCount"]);
                        if (data.ContainsKey("role"))
                            _playerData.GameData.Role = data["role"].ToString();

                        Debug.Log($"PlayerController: Loaded data for {_playerData.UserId}");
                        ApplyPlayerSkin();
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"PlayerController: Error loading player data - {e.Message}");
            }
        }

        private void ApplyPlayerSkin()
        {
            // TODO: Apply visual changes based on role
            // Owner and SuperAdmin get unique skins
            if (_playerData.GameData.IsOwner)
            {
                Debug.Log("PlayerController: Applying Owner skin");
                // Apply owner skin
            }
            else if (_playerData.GameData.IsSuperAdmin)
            {
                Debug.Log("PlayerController: Applying Super Admin skin");
                // Apply super admin skin
            }
            else
            {
                // Default player skin
            }
        }

        private void Update()
        {
            if (!IsLocalPlayer) return;

            HandleMovementInput();
        }

        private void HandleMovementInput()
        {
            // Get input
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");

            // Isometric movement direction
            // In isometric view, "forward" and "right" are rotated 45 degrees
            Vector3 forward = new Vector3(1, 0, 1).normalized;
            Vector3 right = new Vector3(1, 0, -1).normalized;

            _moveDirection = (forward * vertical + right * horizontal).normalized;

            // Move character
            if (_moveDirection.magnitude >= 0.1f)
            {
                Vector3 moveVelocity = _moveDirection * moveSpeed * Time.deltaTime;
                _characterController.Move(moveVelocity);

                // Rotate to face movement direction
                Quaternion targetRotation = Quaternion.LookRotation(_moveDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }

        public void SetPosition(Vector3 position)
        {
            if (_characterController != null)
            {
                _characterController.enabled = false;
                transform.position = position;
                _characterController.enabled = true;
            }
            else
            {
                transform.position = position;
            }
        }

        // Interaction methods
        public void InteractWithSlot(int slotNumber)
        {
            Debug.Log($"PlayerController: Interacting with slot {slotNumber}");
            // TODO: Implement slot interaction logic
        }

        public void InteractWithGate()
        {
            Debug.Log("PlayerController: Interacting with security gate");
            // TODO: Implement gate interaction logic
        }

        public void InteractWithShop()
        {
            Debug.Log("PlayerController: Interacting with shop");
            // TODO: Implement shop interaction logic
        }
    }
}
