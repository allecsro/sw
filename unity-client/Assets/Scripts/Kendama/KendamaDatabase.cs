using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace StealAKendama.Kendama
{
    /// <summary>
    /// Central database of all kendama types
    /// </summary>
    public class KendamaDatabase : MonoBehaviour
    {
        public static KendamaDatabase Instance { get; private set; }

        [Header("Kendama Templates")]
        [SerializeField] private List<KendamaData> allKendamas = new List<KendamaData>();

        private Dictionary<string, KendamaData> _kendamaLookup;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            _kendamaLookup = new Dictionary<string, KendamaData>();

            // Load all kendama data from Resources
            var loadedKendamas = Resources.LoadAll<KendamaData>("KendamaData");
            allKendamas.AddRange(loadedKendamas);

            // If no kendamas in resources, create default set
            if (allKendamas.Count == 0)
            {
                CreateDefaultKendamas();
            }

            // Build lookup dictionary
            foreach (var kendama in allKendamas)
            {
                if (!string.IsNullOrEmpty(kendama.KendamaId))
                {
                    _kendamaLookup[kendama.KendamaId] = kendama;
                }
            }

            Debug.Log($"KendamaDatabase: Initialized with {allKendamas.Count} kendama types");
        }

        /// <summary>
        /// Create default kendama templates (used if no ScriptableObjects exist)
        /// </summary>
        private void CreateDefaultKendamas()
        {
            // RARE TIER - No-brand
            var rareKendama = ScriptableObject.CreateInstance<KendamaData>();
            rareKendama.KendamaId = "rare_nobrand";
            rareKendama.DisplayName = "No-Brand Kendama";
            rareKendama.Rarity = KendamaRarity.Rare;
            rareKendama.Brand = KendamaBrand.None;
            rareKendama.Price = 567;
            rareKendama.IncomePerSecond = 299;
            rareKendama.InitialStock = -1; // Infinite
            rareKendama.Description = "A basic kendama with no brand.";
            allKendamas.Add(rareKendama);

            // SPECIAL TIER - Branded kendamas
            var brands = new[] {
                KendamaBrand.Krom,
                KendamaBrand.Sweets,
                KendamaBrand.Europa,
                KendamaBrand.USA,
                KendamaBrand.Tera,
                KendamaBrand.X
            };

            foreach (var brand in brands)
            {
                var specialKendama = ScriptableObject.CreateInstance<KendamaData>();
                specialKendama.KendamaId = $"special_{brand.ToString().ToLower()}";
                specialKendama.DisplayName = $"{brand} Kendama";
                specialKendama.Rarity = KendamaRarity.Special;
                specialKendama.Brand = brand;
                specialKendama.Price = 10_000_000_000; // 10 Billion
                specialKendama.IncomePerSecond = 2_000_000_000; // 2 Billion/sec
                specialKendama.InitialStock = 5;
                specialKendama.Description = $"A premium {brand} brand kendama.";
                allKendamas.Add(specialKendama);
            }

            // OG TIER - Gold, Silver, Bronze
            var ogTypes = new[] {
                (KendamaType.Gold, "A legendary gold kendama."),
                (KendamaType.Silver, "A legendary silver kendama."),
                (KendamaType.Bronze, "A legendary bronze kendama.")
            };

            foreach (var (type, desc) in ogTypes)
            {
                var ogKendama = ScriptableObject.CreateInstance<KendamaData>();
                ogKendama.KendamaId = $"og_{type.ToString().ToLower()}";
                ogKendama.DisplayName = $"{type} Kendama";
                ogKendama.Rarity = KendamaRarity.OG;
                ogKendama.OGType = type;
                ogKendama.Price = 1_000_000_000_000_000_000; // 1 Quintillion (1,000,000T)
                ogKendama.IncomePerSecond = 1_000_000_000_000; // 1 Trillion/sec
                ogKendama.InitialStock = 1;
                ogKendama.Description = desc;
                allKendamas.Add(ogKendama);
            }

            Debug.Log("KendamaDatabase: Created default kendama set");
        }

        public KendamaData GetKendama(string kendamaId)
        {
            _kendamaLookup.TryGetValue(kendamaId, out var kendama);
            return kendama;
        }

        public List<KendamaData> GetAllKendamas()
        {
            return new List<KendamaData>(allKendamas);
        }

        public List<KendamaData> GetKendamasByRarity(KendamaRarity rarity)
        {
            return allKendamas.Where(k => k.Rarity == rarity).ToList();
        }

        public List<KendamaData> GetAvailableInShop()
        {
            // For now, return all kendamas
            // Later, this can filter by stock availability
            return allKendamas;
        }
    }
}
