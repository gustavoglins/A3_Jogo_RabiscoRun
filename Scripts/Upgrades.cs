using UnityEngine;

namespace SketchRunner
{
    /// Dados que persistem entre partidas (PlayerPrefs).
    public static class SaveData
    {
        public static int Coins
        {
            get { return PlayerPrefs.GetInt("sr_coins", 0); }
            set { PlayerPrefs.SetInt("sr_coins", Mathf.Max(0, value)); }
        }

        public static int Best
        {
            get { return PlayerPrefs.GetInt("sr_best", 0); }
            set { PlayerPrefs.SetInt("sr_best", Mathf.Max(0, value)); }
        }

        public static void Save() { PlayerPrefs.Save(); }
    }

    /// Um upgrade permanente da loja.
    public sealed class UpgradeDef
    {
        public readonly string Id, Name, Desc;
        public readonly int MaxLevel, BaseCost;

        public UpgradeDef(string id, string name, string desc, int maxLevel, int baseCost)
        {
            Id = id; Name = name; Desc = desc; MaxLevel = maxLevel; BaseCost = baseCost;
        }

        public int Level
        {
            get { return PlayerPrefs.GetInt("sr_up_" + Id, 0); }
            set { PlayerPrefs.SetInt("sr_up_" + Id, value); }
        }

        public bool IsMax { get { return Level >= MaxLevel; } }

        /// Custo do próximo nível (cresce ~65% a cada nível).
        public int NextCost { get { return Mathf.RoundToInt(BaseCost * Mathf.Pow(1.65f, Level)); } }
    }

    public static class Upgrades
    {
        public static readonly UpgradeDef Duration = new UpgradeDef("duration", "Poderes Duradouros", "+25% de duração dos poderes por nível", 5, 30);
        public static readonly UpgradeDef Luck = new UpgradeDef("luck", "Sorte de Papel", "+25% de chance de aparecerem poderes", 5, 30);
        public static readonly UpgradeDef Magnet = new UpgradeDef("magnet", "Ímã Forte", "Aumenta o alcance do ímã (+1 por nível)", 5, 25);
        public static readonly UpgradeDef Dash = new UpgradeDef("dash", "Recarga do Dash", "-12% no tempo de espera do dash por nível", 5, 35);
        public static readonly UpgradeDef CoinValue = new UpgradeDef("coin", "Moedas Valiosas", "+20% de moedas ganhas e de pontos por moeda", 5, 40);
        public static readonly UpgradeDef Shield = new UpgradeDef("shield", "Escudo Inicial", "Começa a fase com escudos (1 por nível)", 3, 60);

        public static readonly UpgradeDef[] All = { Duration, Luck, Magnet, Dash, CoinValue, Shield };

        public static float DurationMult { get { return 1f + 0.25f * Duration.Level; } }
        public static float LuckMult { get { return 1f + 0.25f * Luck.Level; } }
        public static float MagnetRadius { get { return 3.5f + 1f * Magnet.Level; } }
        public static float DashCooldownMult { get { return Mathf.Max(0.4f, 1f - 0.12f * Dash.Level); } }
        public static float CoinValueMult { get { return 1f + 0.2f * CoinValue.Level; } }
        public static int StartShields { get { return Shield.Level; } }

        public static bool CanBuy(UpgradeDef d)
        {
            return !d.IsMax && SaveData.Coins >= d.NextCost;
        }

        public static bool TryBuy(UpgradeDef d)
        {
            if (!CanBuy(d)) return false;
            SaveData.Coins -= d.NextCost;
            d.Level = d.Level + 1;
            SaveData.Save();
            return true;
        }
    }
}
