using System.Collections.Generic;
using UnityEngine;
using StealAKendama.Player;

namespace StealAKendama.Base
{
    /// <summary>
    /// Manages the grid-based kendama storage system
    /// </summary>
    public class GridSystem : MonoBehaviour
    {
        [Header("Grid Settings")]
        [SerializeField] private int gridSize = 10;
        [SerializeField] private float slotSpacing = 2f;
        [SerializeField] private GameObject slotPrefab;

        [Header("Visual")]
        [SerializeField] private Material emptySlotMaterial;
        [SerializeField] private Material occupiedSlotMaterial;
        [SerializeField] private Material highlightedSlotMaterial;

        private Dictionary<int, KendamaSlot> _slots = new Dictionary<int, KendamaSlot>();
        private Dictionary<int, string> _kendamaPositions = new Dictionary<int, string>();
        private int _currentGridSize = 10;

        public event System.Action<int> OnSlotClicked;

        private void Start()
        {
            InitializeGrid(gridSize);
        }

        /// <summary>
        /// Initialize grid with specified size
        /// </summary>
        public void InitializeGrid(int size)
        {
            _currentGridSize = size;
            ClearGrid();
            CreateGridSlots();
        }

        /// <summary>
        /// Create grid slots in isometric layout
        /// </summary>
        private void CreateGridSlots()
        {
            // Calculate grid dimensions (make it roughly square)
            int columns = Mathf.CeilToInt(Mathf.Sqrt(_currentGridSize));
            int rows = Mathf.CeilToInt((float)_currentGridSize / columns);

            Debug.Log($"GridSystem: Creating {_currentGridSize} slots in {rows}x{columns} grid");

            for (int i = 0; i < _currentGridSize; i++)
            {
                int row = i / columns;
                int col = i % columns;

                // Isometric position calculation
                float x = (col - row) * slotSpacing;
                float z = (col + row) * slotSpacing * 0.5f;
                Vector3 position = new Vector3(x, 0, z);

                CreateSlot(i, position);
            }

            CenterGrid();
        }

        /// <summary>
        /// Create individual slot
        /// </summary>
        private void CreateSlot(int slotNumber, Vector3 position)
        {
            GameObject slotObj;

            if (slotPrefab != null)
            {
                slotObj = Instantiate(slotPrefab, transform);
            }
            else
            {
                // Create simple cube as placeholder
                slotObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
                slotObj.transform.SetParent(transform);
                slotObj.transform.localScale = new Vector3(1.5f, 0.1f, 1.5f);
            }

            slotObj.transform.localPosition = position;
            slotObj.name = $"Slot_{slotNumber}";

            // Add or get KendamaSlot component
            var slot = slotObj.GetComponent<KendamaSlot>();
            if (slot == null)
            {
                slot = slotObj.AddComponent<KendamaSlot>();
            }

            slot.Initialize(slotNumber);
            slot.OnSlotClicked += HandleSlotClicked;

            _slots[slotNumber] = slot;
        }

        /// <summary>
        /// Center the grid at origin
        /// </summary>
        private void CenterGrid()
        {
            // Calculate bounds
            Vector3 center = Vector3.zero;
            foreach (var slot in _slots.Values)
            {
                center += slot.transform.localPosition;
            }
            center /= _slots.Count;

            // Offset all slots to center grid
            foreach (var slot in _slots.Values)
            {
                slot.transform.localPosition -= center;
            }
        }

        /// <summary>
        /// Clear all existing slots
        /// </summary>
        private void ClearGrid()
        {
            foreach (var slot in _slots.Values)
            {
                if (slot != null)
                {
                    slot.OnSlotClicked -= HandleSlotClicked;
                    Destroy(slot.gameObject);
                }
            }

            _slots.Clear();
            _kendamaPositions.Clear();
        }

        /// <summary>
        /// Expand grid to new size (used after rebirth)
        /// </summary>
        public void ExpandGrid(int newSize)
        {
            if (newSize <= _currentGridSize)
            {
                Debug.LogWarning($"GridSystem: New size {newSize} is not larger than current {_currentGridSize}");
                return;
            }

            Debug.Log($"GridSystem: Expanding grid from {_currentGridSize} to {newSize}");

            // Save current kendama positions
            var currentPositions = new Dictionary<int, string>(_kendamaPositions);

            // Recreate grid with new size
            InitializeGrid(newSize);

            // Restore kendama positions
            foreach (var kvp in currentPositions)
            {
                if (_slots.ContainsKey(kvp.Key))
                {
                    SetSlotOccupied(kvp.Key, kvp.Value);
                }
            }
        }

        /// <summary>
        /// Place kendama in slot
        /// </summary>
        public bool PlaceKendamaInSlot(int slotNumber, string kendamaId, GameObject kendamaPrefab = null)
        {
            if (!_slots.ContainsKey(slotNumber))
            {
                Debug.LogError($"GridSystem: Slot {slotNumber} does not exist");
                return false;
            }

            if (_kendamaPositions.ContainsKey(slotNumber))
            {
                Debug.LogWarning($"GridSystem: Slot {slotNumber} is already occupied");
                return false;
            }

            _kendamaPositions[slotNumber] = kendamaId;
            var slot = _slots[slotNumber];
            slot.PlaceKendama(kendamaId, kendamaPrefab);

            return true;
        }

        /// <summary>
        /// Remove kendama from slot
        /// </summary>
        public bool RemoveKendamaFromSlot(int slotNumber)
        {
            if (!_slots.ContainsKey(slotNumber))
            {
                Debug.LogError($"GridSystem: Slot {slotNumber} does not exist");
                return false;
            }

            if (!_kendamaPositions.ContainsKey(slotNumber))
            {
                Debug.LogWarning($"GridSystem: Slot {slotNumber} is already empty");
                return false;
            }

            _kendamaPositions.Remove(slotNumber);
            var slot = _slots[slotNumber];
            slot.RemoveKendama();

            return true;
        }

        /// <summary>
        /// Check if slot is occupied
        /// </summary>
        public bool IsSlotOccupied(int slotNumber)
        {
            return _kendamaPositions.ContainsKey(slotNumber);
        }

        /// <summary>
        /// Get kendama ID in slot
        /// </summary>
        public string GetKendamaInSlot(int slotNumber)
        {
            _kendamaPositions.TryGetValue(slotNumber, out string kendamaId);
            return kendamaId;
        }

        /// <summary>
        /// Find first empty slot
        /// </summary>
        public int? FindEmptySlot()
        {
            for (int i = 0; i < _currentGridSize; i++)
            {
                if (!_kendamaPositions.ContainsKey(i))
                {
                    return i;
                }
            }
            return null;
        }

        /// <summary>
        /// Set slot occupied state (for visual update)
        /// </summary>
        private void SetSlotOccupied(int slotNumber, string kendamaId)
        {
            if (_slots.ContainsKey(slotNumber))
            {
                _kendamaPositions[slotNumber] = kendamaId;
                _slots[slotNumber].SetOccupied(true);
            }
        }

        /// <summary>
        /// Handle slot click
        /// </summary>
        private void HandleSlotClicked(int slotNumber)
        {
            Debug.Log($"GridSystem: Slot {slotNumber} clicked");
            OnSlotClicked?.Invoke(slotNumber);
        }

        /// <summary>
        /// Get all kendama positions
        /// </summary>
        public Dictionary<int, string> GetKendamaPositions()
        {
            return new Dictionary<int, string>(_kendamaPositions);
        }

        /// <summary>
        /// Load kendama positions from data
        /// </summary>
        public void LoadKendamaPositions(Dictionary<int, string> positions)
        {
            _kendamaPositions.Clear();

            foreach (var kvp in positions)
            {
                if (_slots.ContainsKey(kvp.Key))
                {
                    _kendamaPositions[kvp.Key] = kvp.Value;
                    _slots[kvp.Key].SetOccupied(true);
                    // TODO: Instantiate actual kendama visual
                }
            }
        }
    }
}
