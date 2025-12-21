using System;
using UnityEngine;
using StealAKendama.Firebase;

namespace StealAKendama.Economy
{
    /// <summary>
    /// Manages currency operations and formatting
    /// </summary>
    public class CurrencyManager : MonoBehaviour
    {
        public static CurrencyManager Instance { get; private set; }

        public double CurrentCoins { get; private set; }

        public event Action<double> OnCoinsChanged;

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

        public void Initialize(double startingCoins)
        {
            CurrentCoins = startingCoins;
            OnCoinsChanged?.Invoke(CurrentCoins);
        }

        public void AddCoins(double amount)
        {
            CurrentCoins += amount;
            OnCoinsChanged?.Invoke(CurrentCoins);

            // Sync with database
            if (AuthManager.Instance.IsSignedIn)
            {
                DatabaseManager.Instance.UpdateUserCoins(AuthManager.Instance.UserId, CurrentCoins);
            }
        }

        public bool TrySpendCoins(double amount)
        {
            if (CurrentCoins >= amount)
            {
                CurrentCoins -= amount;
                OnCoinsChanged?.Invoke(CurrentCoins);

                // Sync with database
                if (AuthManager.Instance.IsSignedIn)
                {
                    DatabaseManager.Instance.UpdateUserCoins(AuthManager.Instance.UserId, CurrentCoins);
                }

                return true;
            }

            return false;
        }

        public void SetCoins(double amount)
        {
            CurrentCoins = amount;
            OnCoinsChanged?.Invoke(CurrentCoins);

            // Sync with database
            if (AuthManager.Instance.IsSignedIn)
            {
                DatabaseManager.Instance.UpdateUserCoins(AuthManager.Instance.UserId, CurrentCoins);
            }
        }

        /// <summary>
        /// Format large numbers with suffixes (K, M, B, T, etc.)
        /// </summary>
        public static string FormatCurrency(double amount)
        {
            if (amount < 1000)
                return amount.ToString("0");

            string[] suffixes = { "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };
            int suffixIndex = 0;

            while (amount >= 1000 && suffixIndex < suffixes.Length - 1)
            {
                amount /= 1000;
                suffixIndex++;
            }

            return $"{amount:0.##}{suffixes[suffixIndex]}";
        }

        /// <summary>
        /// Format with full precision for tooltips
        /// </summary>
        public static string FormatCurrencyDetailed(double amount)
        {
            return amount.ToString("N0"); // With thousand separators
        }

        /// <summary>
        /// Check if player can afford an amount
        /// </summary>
        public bool CanAfford(double amount)
        {
            return CurrentCoins >= amount;
        }

        /// <summary>
        /// Get formatted current coins
        /// </summary>
        public string GetFormattedCoins()
        {
            return FormatCurrency(CurrentCoins);
        }

        /// <summary>
        /// Get formatted current coins with full detail
        /// </summary>
        public string GetFormattedCoinsDetailed()
        {
            return FormatCurrencyDetailed(CurrentCoins);
        }
    }
}
