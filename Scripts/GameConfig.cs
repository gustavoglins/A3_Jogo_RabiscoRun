using UnityEngine;

namespace SketchRunner
{
    /// Todos os valores de ajuste do jogo ficam aqui. Mexa à vontade.
    public static class GameConfig
    {
        // ---------- Visual ----------
        /// true = mostra só caixas coloridas (os colisores), sem a arte de papel.
        public static bool CollisionBoxesOnly = false;
        public const float CameraSize = 6f;          // metade da altura da tela, em unidades
        public const float BoilFps = 8f;             // "tremida" do traço a lápis (quadros por segundo)
        public static readonly Color PaperColor = new Color(0.97f, 0.95f, 0.89f);
        public static readonly Color Pencil = new Color(0.17f, 0.17f, 0.23f);

        // ---------- Jogador ----------
        public const float MoveSpeed = 7.5f;
        public const float GroundAccel = 90f;
        public const float AirAccel = 55f;
        public const float JumpSpeed = 17f;
        public const float Gravity = 50f;
        public const float FallMultiplier = 1.4f;    // gravidade extra na descida
        public const float JumpCutMultiplier = 2.6f; // soltar o botão cedo = pulo mais curto
        public const float MaxFallSpeed = 24f;
        public const float CoyoteTime = 0.1f;
        public const float JumpBufferTime = 0.12f;
        public const float DashSpeed = 20f;
        public const float DashTime = 0.18f;
        public const float DashCooldown = 1.4f;
        public const float StompBounce = 12f;

        // ---------- Borracha (perseguidor que obriga a avançar) ----------
        public static bool EraserEnabled = true;
        public const float EraserStartGap = 12f;
        public const float EraserStartSpeed = 2.6f;
        public const float EraserAcceleration = 0.035f;
        public const float EraserMaxSpeed = 7.2f;
        public const float EraserMaxGap = 12f;

        // ---------- Mundo ----------
        public const float MinPlatformY = -2.5f;
        public const float MaxPlatformY = 6.5f;
        public const float DifficultyDistance = 500f; // metros até a dificuldade máxima

        // ---------- Derivados (se mudar o pulo, o gerador de fase se adapta sozinho) ----------
        public static float JumpHeight { get { return JumpSpeed * JumpSpeed / (2f * Gravity); } }
        public static float MaxStepUp { get { return JumpHeight * 0.8f; } }

        /// Maior vão (borda a borda) que um pulo atravessa quando o próximo piso está dy acima (ou abaixo).
        public static float MaxGap(float dy)
        {
            dy = Mathf.Min(dy, JumpHeight - 0.4f);
            float tUp = JumpSpeed / Gravity;
            float tDown = Mathf.Sqrt(2f * (JumpHeight - dy) / (Gravity * FallMultiplier));
            return Mathf.Max(1.5f, MoveSpeed * (tUp + tDown) - 0.7f);
        }
    }
}
