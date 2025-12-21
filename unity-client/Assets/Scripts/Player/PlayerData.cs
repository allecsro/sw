using System;
using System.Collections.Generic;
using UnityEngine;

namespace StealAKendama.Player
{
    /// <summary>
    /// Stores player data
    /// </summary>
    [Serializable]
    public class PlayerData
    {
        public string UserId;
        public PlayerProfile Profile;
        public PlayerGameData GameData;
        public Dictionary<string, KendamaInstance> Inventory;
        public PlayerBase Base;
        public PlayerStats Stats;

        public PlayerData()
        {
            Profile = new PlayerProfile();
            GameData = new PlayerGameData();
            Inventory = new Dictionary<string, KendamaInstance>();
            Base = new PlayerBase();
            Stats = new PlayerStats();
        }
    }

    [Serializable]
    public class PlayerProfile
    {
        public string Username;
        public string Email;
        public long CreatedAt;
        public long LastLogin;
    }

    [Serializable]
    public class PlayerGameData
    {
        public double Coins;
        public int RebirthCount;
        public string CurrentServerId;
        public string Role; // "player", "admin", "superadmin", "owner"

        public PlayerGameData()
        {
            Coins = 750.0;
            RebirthCount = 0;
            Role = "player";
        }

        public bool IsOwner => Role == "owner";
        public bool IsSuperAdmin => Role == "superadmin";
        public bool IsAdmin => Role == "admin";
        public bool HasAdminPrivileges => IsOwner || IsSuperAdmin || IsAdmin;
    }

    [Serializable]
    public class KendamaInstance
    {
        public string InstanceId;
        public string Rarity; // "rare", "special", "og"
        public string Brand; // "none", "krom", "sweets", etc.
        public string Type; // For OG: "gold", "silver", "bronze"
        public long AcquiredAt;
        public int? PlacedInSlot;

        // Reference to the kendama template data
        public double IncomePerSecond;
        public double PurchasePrice;
    }

    [Serializable]
    public class PlayerBase
    {
        public int GridSize;
        public Dictionary<int, string> KendamaPositions; // Slot number -> Kendama instance ID
        public SecurityGateData SecurityGate;

        public PlayerBase()
        {
            GridSize = 10;
            KendamaPositions = new Dictionary<int, string>();
            SecurityGate = new SecurityGateData();
        }
    }

    [Serializable]
    public class SecurityGateData
    {
        public bool IsActive;
        public int TimerSeconds;
        public long? ActivatedAt;

        public SecurityGateData()
        {
            IsActive = false;
            TimerSeconds = 60;
            ActivatedAt = null;
        }
    }

    [Serializable]
    public class PlayerStats
    {
        public int KendasmasStolen;
        public int KendasmasLost;
        public double TotalIncomeEarned;

        public PlayerStats()
        {
            KendasmasStolen = 0;
            KendasmasLost = 0;
            TotalIncomeEarned = 0.0;
        }
    }
}
