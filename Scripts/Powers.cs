using UnityEngine;

namespace SketchRunner
{
    /// Poderes que aparecem na fase (itens coletáveis).
    public enum PowerType { Shield = 0, Wings = 1, Magnet = 2, Star = 3, Turbo = 4 }

    public static class PowerInfo
    {
        public static readonly string[] Names = { "Escudo", "Asas de Papel", "Ímã", "Estrela x2", "Turbo" };

        public static readonly string[] Desc =
        {
            "Absorve 1 golpe (acumula até 3)",
            "Pulo duplo",
            "Atrai as moedas",
            "Dobra os pontos",
            "Dash sem espera"
        };

        public static readonly Color[] Colors =
        {
            new Color(0.35f, 0.62f, 0.96f),
            new Color(0.55f, 0.80f, 0.95f),
            new Color(0.93f, 0.33f, 0.33f),
            new Color(1.00f, 0.80f, 0.18f),
            new Color(1.00f, 0.55f, 0.15f)
        };

        /// Duração base em segundos (o Escudo não tem tempo: some quando absorve um golpe).
        public static float BaseDuration(PowerType t)
        {
            switch (t)
            {
                case PowerType.Wings: return 12f;
                case PowerType.Magnet: return 12f;
                case PowerType.Star: return 10f;
                case PowerType.Turbo: return 8f;
                default: return 0f;
            }
        }
    }

    /// Poderes ativos do jogador na partida atual.
    public sealed class PowerState
    {
        public const int MaxShields = 3;
        public int Shields;
        public readonly float[] Timers = new float[5];
        public readonly float[] Totals = new float[5];

        public bool Active(PowerType t) { return Timers[(int)t] > 0f; }

        public float Fraction(PowerType t)
        {
            int i = (int)t;
            return Totals[i] > 0f ? Mathf.Clamp01(Timers[i] / Totals[i]) : 0f;
        }

        public void Give(PowerType t)
        {
            if (t == PowerType.Shield)
            {
                Shields = Mathf.Min(MaxShields, Shields + 1);
                return;
            }
            float d = PowerInfo.BaseDuration(t) * Upgrades.DurationMult;
            Timers[(int)t] = d;
            Totals[(int)t] = d;
        }

        public void Tick(float dt)
        {
            for (int i = 1; i < Timers.Length; i++)
                if (Timers[i] > 0f) Timers[i] = Mathf.Max(0f, Timers[i] - dt);
        }
    }
}
