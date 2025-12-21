using UnityEngine;

namespace StealAKendama.Kendama
{
    /// <summary>
    /// ScriptableObject for Kendama template data
    /// </summary>
    [CreateAssetMenu(fileName = "New Kendama", menuName = "Steal a Kendama/Kendama Data")]
    public class KendamaData : ScriptableObject
    {
        [Header("Identification")]
        public string KendamaId;
        public string DisplayName;

        [Header("Rarity")]
        public KendamaRarity Rarity;

        [Header("Type/Brand")]
        public KendamaBrand Brand; // For Special tier
        public KendamaType OGType; // For OG tier

        [Header("Economics")]
        public double Price;
        public double IncomePerSecond;

        [Header("Visual")]
        public GameObject Prefab;
        public Sprite Icon;
        public Material Material;

        [Header("Shop")]
        public int InitialStock = -1; // -1 = infinite stock
        public string Description;

        public string GetFullName()
        {
            switch (Rarity)
            {
                case KendamaRarity.Rare:
                    return "No-Brand Kendama";
                case KendamaRarity.Special:
                    return $"{Brand} Kendama";
                case KendamaRarity.OG:
                    return $"{OGType} Kendama";
                default:
                    return DisplayName;
            }
        }

        public Color GetRarityColor()
        {
            switch (Rarity)
            {
                case KendamaRarity.Rare:
                    return new Color(0.5f, 0.5f, 0.5f); // Gray
                case KendamaRarity.Special:
                    return new Color(0.3f, 0.5f, 1f); // Blue
                case KendamaRarity.OG:
                    return new Color(1f, 0.8f, 0f); // Gold
                default:
                    return Color.white;
            }
        }
    }

    public enum KendamaRarity
    {
        Rare,    // No-brand - 567 coins, 299/sec
        Special, // Branded - 10B coins, 2B/sec
        OG       // Gold/Silver/Bronze - 1,000,000T coins, 1T/sec
    }

    public enum KendamaBrand
    {
        None,   // For Rare tier
        Krom,
        Sweets,
        Europa,
        USA,
        Tera,
        X
    }

    public enum KendamaType
    {
        None,   // For non-OG tiers
        Gold,
        Silver,
        Bronze
    }
}
