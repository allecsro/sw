using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using StealAKendama.Player;

namespace StealAKendama.Economy
{
    /// <summary>
    /// Calculates and applies passive income from kendamas
    /// </summary>
    public class IncomeCalculator : MonoBehaviour
    {
        public static IncomeCalculator Instance { get; private set; }

        [Header("Settings")]
        [SerializeField] private float updateInterval = 1.0f; // Income tick every second

        private float _timer = 0f;
        private double _totalIncomePerSecond = 0;
        private Dictionary<string, KendamaInstance> _placedKendamas = new Dictionary<string, KendamaInstance>();

        public double TotalIncomePerSecond => _totalIncomePerSecond;

        public event System.Action<double> OnIncomeGenerated;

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

        private void Update()
        {
            _timer += Time.deltaTime;

            if (_timer >= updateInterval)
            {
                _timer = 0f;
                GenerateIncome();
            }
        }

        /// <summary>
        /// Update the list of kendamas generating income
        /// </summary>
        public void UpdatePlacedKendamas(Dictionary<string, KendamaInstance> inventory, Dictionary<int, string> kendamaPositions)
        {
            _placedKendamas.Clear();
            _totalIncomePerSecond = 0;

            // Find all kendamas that are placed in slots
            foreach (var kvp in inventory)
            {
                var kendama = kvp.Value;
                if (kendama.PlacedInSlot.HasValue)
                {
                    _placedKendamas[kvp.Key] = kendama;
                    _totalIncomePerSecond += kendama.IncomePerSecond;
                }
            }

            Debug.Log($"IncomeCalculator: Updated placed kendamas. Total income/sec: {CurrencyManager.FormatCurrency(_totalIncomePerSecond)}");
        }

        /// <summary>
        /// Recalculate total income per second
        /// </summary>
        public void RecalculateIncome()
        {
            _totalIncomePerSecond = 0;

            foreach (var kendama in _placedKendamas.Values)
            {
                _totalIncomePerSecond += kendama.IncomePerSecond;
            }
        }

        /// <summary>
        /// Generate income for this tick
        /// </summary>
        private void GenerateIncome()
        {
            if (_totalIncomePerSecond > 0)
            {
                double incomeAmount = _totalIncomePerSecond * updateInterval;
                CurrencyManager.Instance.AddCoins(incomeAmount);
                OnIncomeGenerated?.Invoke(incomeAmount);
            }
        }

        /// <summary>
        /// Calculate offline income (when player was not playing)
        /// </summary>
        public double CalculateOfflineIncome(long offlineSeconds)
        {
            double offlineIncome = _totalIncomePerSecond * offlineSeconds;
            Debug.Log($"IncomeCalculator: Calculated offline income for {offlineSeconds} seconds: {CurrencyManager.FormatCurrency(offlineIncome)}");
            return offlineIncome;
        }

        /// <summary>
        /// Add a kendama to income calculation
        /// </summary>
        public void AddKendamaToIncome(string kendamaId, KendamaInstance kendama)
        {
            if (!_placedKendamas.ContainsKey(kendamaId))
            {
                _placedKendamas[kendamaId] = kendama;
                _totalIncomePerSecond += kendama.IncomePerSecond;
                Debug.Log($"IncomeCalculator: Added kendama to income. New total: {CurrencyManager.FormatCurrency(_totalIncomePerSecond)}/sec");
            }
        }

        /// <summary>
        /// Remove a kendama from income calculation
        /// </summary>
        public void RemoveKendamaFromIncome(string kendamaId)
        {
            if (_placedKendamas.TryGetValue(kendamaId, out var kendama))
            {
                _totalIncomePerSecond -= kendama.IncomePerSecond;
                _placedKendamas.Remove(kendamaId);
                Debug.Log($"IncomeCalculator: Removed kendama from income. New total: {CurrencyManager.FormatCurrency(_totalIncomePerSecond)}/sec");
            }
        }

        /// <summary>
        /// Get formatted income per second display
        /// </summary>
        public string GetFormattedIncomePerSecond()
        {
            return $"{CurrencyManager.FormatCurrency(_totalIncomePerSecond)}/sec";
        }
    }
}
