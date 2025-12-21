using UnityEngine;

namespace StealAKendama.Base
{
    /// <summary>
    /// Individual grid slot for holding kendamas
    /// </summary>
    public class KendamaSlot : MonoBehaviour
    {
        [Header("Visual")]
        [SerializeField] private Renderer slotRenderer;
        [SerializeField] private Transform kendamaPosition;

        private int _slotNumber;
        private bool _isOccupied = false;
        private string _kendamaId;
        private GameObject _currentKendama;

        public int SlotNumber => _slotNumber;
        public bool IsOccupied => _isOccupied;
        public string KendamaId => _kendamaId;

        public event System.Action<int> OnSlotClicked;

        public void Initialize(int slotNumber)
        {
            _slotNumber = slotNumber;

            // Get or create renderer
            if (slotRenderer == null)
            {
                slotRenderer = GetComponent<Renderer>();
            }

            // Create kendama position if not exists
            if (kendamaPosition == null)
            {
                GameObject posObj = new GameObject("KendamaPosition");
                posObj.transform.SetParent(transform);
                posObj.transform.localPosition = new Vector3(0, 0.5f, 0); // Slightly above slot
                kendamaPosition = posObj.transform;
            }

            SetOccupied(false);
        }

        /// <summary>
        /// Place kendama in this slot
        /// </summary>
        public void PlaceKendama(string kendamaId, GameObject kendamaPrefab = null)
        {
            _kendamaId = kendamaId;
            SetOccupied(true);

            // Remove existing kendama if any
            if (_currentKendama != null)
            {
                Destroy(_currentKendama);
            }

            // Instantiate kendama visual
            if (kendamaPrefab != null)
            {
                _currentKendama = Instantiate(kendamaPrefab, kendamaPosition);
                _currentKendama.transform.localPosition = Vector3.zero;
                _currentKendama.name = $"Kendama_{kendamaId}";
            }
            else
            {
                // Create placeholder sphere
                _currentKendama = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                _currentKendama.transform.SetParent(kendamaPosition);
                _currentKendama.transform.localPosition = Vector3.zero;
                _currentKendama.transform.localScale = Vector3.one * 0.5f;
                _currentKendama.name = $"Kendama_{kendamaId}_Placeholder";

                // Random color for visual distinction
                var renderer = _currentKendama.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material.color = Random.ColorHSV();
                }
            }

            Debug.Log($"KendamaSlot: Placed kendama {kendamaId} in slot {_slotNumber}");
        }

        /// <summary>
        /// Remove kendama from this slot
        /// </summary>
        public void RemoveKendama()
        {
            _kendamaId = null;
            SetOccupied(false);

            if (_currentKendama != null)
            {
                Destroy(_currentKendama);
                _currentKendama = null;
            }

            Debug.Log($"KendamaSlot: Removed kendama from slot {_slotNumber}");
        }

        /// <summary>
        /// Set occupied state and update visuals
        /// </summary>
        public void SetOccupied(bool occupied)
        {
            _isOccupied = occupied;
            UpdateVisual();
        }

        /// <summary>
        /// Update slot visual based on state
        /// </summary>
        private void UpdateVisual()
        {
            if (slotRenderer == null) return;

            if (_isOccupied)
            {
                // Occupied: darker color
                slotRenderer.material.color = new Color(0.3f, 0.5f, 0.3f);
            }
            else
            {
                // Empty: lighter color
                slotRenderer.material.color = new Color(0.7f, 0.7f, 0.7f);
            }
        }

        /// <summary>
        /// Highlight slot (for interaction feedback)
        /// </summary>
        public void SetHighlighted(bool highlighted)
        {
            if (slotRenderer == null) return;

            if (highlighted)
            {
                slotRenderer.material.color = Color.yellow;
            }
            else
            {
                UpdateVisual();
            }
        }

        private void OnMouseEnter()
        {
            SetHighlighted(true);
        }

        private void OnMouseExit()
        {
            SetHighlighted(false);
        }

        private void OnMouseDown()
        {
            OnSlotClicked?.Invoke(_slotNumber);
        }
    }
}
