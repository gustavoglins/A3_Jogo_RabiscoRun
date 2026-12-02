using System.Collections.Generic;
using UnityEngine;

namespace SketchRunner
{
    /// Interface desenhada com IMGUI (OnGUI): não precisa de Canvas, fontes nem pacotes extras.
    /// Layout em 1280x720 "virtuais", escalado pela altura da tela.
    public sealed class GameUI : MonoBehaviour
    {
        struct Floater
        {
            public string Text;
            public Vector3 World;
            public float Age;
            public Color Color;
        }

        sealed class IntCache
        {
            int v = int.MinValue;
            string s = "0";
            public string Get(int x)
            {
                if (x != v) { v = x; s = x.ToString(); }
                return s;
            }
        }

        const float FloaterLife = 1.1f;

        readonly List<Floater> floaters = new List<Floater>();
        readonly IntCache cScore = new IntCache(), cMeters = new IntCache(), cCoins = new IntCache();

        GUIStyle sLabel, sSmall, sBig, sBigRight, sTitle, sTitle2, sCenter, sCenterSmall, sRight, sFloater, sPanel, sButton, sButtonSmall;
        bool stylesReady;
        float scale = 1f;
        static Color Ink { get { return GameConfig.Pencil; } }

        // ------------------------------------------------------------------
        public void AddPopup(string text, Vector3 world, Color color)
        {
            floaters.Add(new Floater { Text = text, World = world, Age = 0f, Color = color });
            if (floaters.Count > 24) floaters.RemoveAt(0);
        }

        void Update()
        {
            for (int i = floaters.Count - 1; i >= 0; i--)
            {
                Floater f = floaters[i];
                f.Age += Time.unscaledDeltaTime;
                if (f.Age > FloaterLife) floaters.RemoveAt(i);
                else floaters[i] = f;
            }
        }

        // ------------------------------------------------------------------
        GUIStyle Make(int size, FontStyle fs, TextAnchor anchor)
        {
            var s = new GUIStyle(GUI.skin.label);
            s.fontSize = size;
            s.fontStyle = fs;
            s.alignment = anchor;
            s.wordWrap = false;
            s.clipping = TextClipping.Overflow;
            s.normal.textColor = GameConfig.Pencil;
            return s;
        }

        GUIStyle MakeButton(int size)
        {
            var b = new GUIStyle(GUI.skin.button);
            b.fontSize = size;
            b.fontStyle = FontStyle.Bold;
            b.alignment = TextAnchor.MiddleCenter;
            b.border = new RectOffset(14, 14, 14, 14);
            b.normal.background = SketchArt.ButtonTex;
            b.focused.background = SketchArt.ButtonTex;
            b.hover.background = SketchArt.ButtonHotTex;
            b.active.background = SketchArt.ButtonHotTex;
            b.normal.textColor = GameConfig.Pencil;
            b.focused.textColor = GameConfig.Pencil;
            b.hover.textColor = GameConfig.Pencil;
            b.active.textColor = GameConfig.Pencil;
            return b;
        }

        void EnsureStyles()
        {
            if (stylesReady) return;
            stylesReady = true;
            sLabel = Make(28, FontStyle.Bold, TextAnchor.MiddleLeft);
            sSmall = Make(20, FontStyle.Normal, TextAnchor.MiddleLeft);
            sBig = Make(56, FontStyle.Bold, TextAnchor.MiddleLeft);
            sBigRight = Make(56, FontStyle.Bold, TextAnchor.MiddleRight);
            sTitle = Make(104, FontStyle.Bold, TextAnchor.MiddleCenter);
            sTitle2 = Make(60, FontStyle.Bold, TextAnchor.MiddleCenter);
            sCenter = Make(28, FontStyle.Bold, TextAnchor.MiddleCenter);
            sCenterSmall = Make(22, FontStyle.Normal, TextAnchor.MiddleCenter);
            sRight = Make(28, FontStyle.Bold, TextAnchor.MiddleRight);
            sFloater = Make(30, FontStyle.Bold, TextAnchor.MiddleCenter);

            sPanel = new GUIStyle(GUI.skin.box);
            sPanel.normal.background = SketchArt.PanelTex;
            sPanel.border = new RectOffset(26, 26, 26, 26);

            sButton = MakeButton(30);
            sButtonSmall = MakeButton(24);
        }

        // ------------------------------------------------------------------
        void L(Rect r, string text, GUIStyle st, Color color)
        {
            Color old = st.normal.textColor;
            st.normal.textColor = color;
            GUI.Label(r, text, st);
            st.normal.textColor = old;
        }

        void Dim(float W, float H, float a)
        {
            GUI.color = new Color(0.97f, 0.95f, 0.89f, a);
            GUI.DrawTexture(new Rect(0f, 0f, W, H), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        void Bar(Rect r, float fill, Color c)
        {
            GUI.color = new Color(0f, 0f, 0f, 0.2f);
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = c;
            GUI.DrawTexture(new Rect(r.x + 2f, r.y + 2f, (r.width - 4f) * Mathf.Clamp01(fill), r.height - 4f), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        void RotateGui(float angle, Vector2 pivot)
        {
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f))
                         * Matrix4x4.TRS(new Vector3(pivot.x, pivot.y, 0f), Quaternion.Euler(0f, 0f, angle), Vector3.one)
                         * Matrix4x4.TRS(new Vector3(-pivot.x, -pivot.y, 0f), Quaternion.identity, Vector3.one);
        }

        void ResetGui()
        {
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        }

        // ------------------------------------------------------------------
        void OnGUI()
        {
            var gm = GameManager.I;
            if (gm == null) return;
            EnsureStyles();

            scale = Screen.height / 720f;
            ResetGui();
            float W = Screen.width / scale;
            const float H = 720f;

            switch (gm.State)
            {
                case GameState.Menu: DrawMenu(gm, W, H); break;
                case GameState.Playing: DrawHud(gm, W, H); break;
                case GameState.Paused: DrawHud(gm, W, H); DrawPause(gm, W, H); break;
                case GameState.GameOver: DrawHud(gm, W, H); DrawGameOver(gm, W, H); break;
                case GameState.Shop: DrawShop(gm, W, H); break;
            }

            DrawFloaters(gm);
        }

        // ---------------- HUD ----------------
        void DrawHud(GameManager gm, float W, float H)
        {
            var p = gm.Player;
            if (p == null) return;

            // painel de pontos
            GUI.Box(new Rect(14f, 10f, 350f, 120f), GUIContent.none, sPanel);
            L(new Rect(38f, 18f, 200f, 24f), "PONTOS", sSmall, Ink);
            L(new Rect(38f, 36f, 310f, 58f), cScore.Get(gm.TotalScore), sBig, Ink);
            L(new Rect(38f, 92f, 90f, 30f), cMeters.Get(Mathf.FloorToInt(gm.Meters)), sRight, Ink);
            L(new Rect(132f, 92f, 40f, 30f), "m", sSmall, Ink);
            GUI.DrawTexture(new Rect(196f, 92f, 30f, 30f), SketchArt.CoinTex);
            L(new Rect(232f, 92f, 110f, 30f), cCoins.Get(gm.CoinsCollected), sLabel, Ink);

            // escudos
            Texture2D shieldIcon = SketchArt.IconTex(PowerType.Shield);
            for (int i = 0; i < p.Powers.Shields; i++)
                GUI.DrawTexture(new Rect(20f + i * 40f, 136f, 36f, 36f), shieldIcon);

            // poderes com tempo
            int row = 0;
            for (int i = 1; i < 5; i++)
            {
                var t = (PowerType)i;
                if (!p.Powers.Active(t)) continue;
                float y = 16f + row * 56f;
                GUI.DrawTexture(new Rect(W - 66f, y, 48f, 48f), SketchArt.IconTex(t));
                Bar(new Rect(W - 66f - 156f, y + 17f, 148f, 14f), p.Powers.Fraction(t), PowerInfo.Colors[i]);
                row++;
            }

            // dash
            float dr = p.DashReady;
            L(new Rect(20f, H - 70f, 260f, 24f), "DASH  (Shift)", sSmall, Ink);
            Bar(new Rect(20f, H - 44f, 190f, 16f), dr, dr >= 1f ? new Color(0.35f, 0.75f, 0.40f) : new Color(1f, 0.65f, 0.25f));

            // aviso da borracha chegando
            if (gm.Chaser != null && !p.Dead)
            {
                float gap = p.transform.position.x - gm.Chaser.Front;
                float a = Mathf.Clamp01((9f - gap) / 6f);
                if (a > 0.01f)
                {
                    GUI.color = new Color(1f, 0.45f, 0.55f, a * 0.55f);
                    GUI.DrawTexture(new Rect(0f, 0f, 40f, H), Texture2D.whiteTexture);
                    GUI.color = Color.white;
                    if (a > 0.3f && ((int)(Time.unscaledTime * 6f) % 2 == 0))
                        L(new Rect(2f, H * 0.5f - 40f, 80f, 80f), "!", sBig, new Color(0.75f, 0.15f, 0.25f));
                }
            }
        }

        // ---------------- Menu ----------------
        void DrawMenu(GameManager gm, float W, float H)
        {
            float cx = W * 0.5f;

            RotateGui(-3f, new Vector2(cx, 125f));
            L(new Rect(cx - 520f + 5f, 65f + 5f, 1040f, 120f), "RABISCO RUN", sTitle, new Color(0f, 0f, 0f, 0.15f));
            L(new Rect(cx - 520f, 65f, 1040f, 120f), "RABISCO RUN", sTitle, Ink);
            ResetGui();
            L(new Rect(cx - 400f, 190f, 800f, 36f), "um jogo de papel e lápis", sCenterSmall, Ink);

            GUI.Box(new Rect(cx - 240f, 262f, 480f, 316f), GUIContent.none, sPanel);
            if (GUI.Button(new Rect(cx - 190f, 290f, 380f, 72f), "JOGAR  (Enter)", sButton))
            {
                Sfx.Click();
                gm.StartRun();
            }
            if (GUI.Button(new Rect(cx - 190f, 376f, 380f, 72f), "LOJA  (S)", sButton))
            {
                gm.OpenShop(GameState.Menu);
            }
            L(new Rect(cx - 200f, 470f, 400f, 36f), "Recorde: " + SaveData.Best, sCenter, Ink);
            L(new Rect(cx - 200f, 508f, 400f, 36f), "Moedas: " + SaveData.Coins, sCenter, new Color(0.75f, 0.52f, 0.05f));

            L(new Rect(cx - 560f, H - 54f, 1120f, 30f),
              "A / D mover   |   W ou Espaço pular   |   Shift dash   |   Esc pausa", sCenterSmall, Ink);
        }

        // ---------------- Pausa ----------------
        void DrawPause(GameManager gm, float W, float H)
        {
            float cx = W * 0.5f;
            Dim(W, H, 0.55f);
            GUI.Box(new Rect(cx - 250f, 190f, 500f, 330f), GUIContent.none, sPanel);
            L(new Rect(cx - 230f, 214f, 460f, 80f), "PAUSADO", sTitle2, Ink);
            if (GUI.Button(new Rect(cx - 190f, 318f, 380f, 70f), "CONTINUAR  (Esc)", sButton)) gm.Resume();
            if (GUI.Button(new Rect(cx - 190f, 404f, 380f, 70f), "MENU", sButton)) gm.GoMenu();
        }

        // ---------------- Fim de jogo ----------------
        void Row(float x, float y, string a, string b, string c)
        {
            L(new Rect(x, y, 260f, 40f), a, sLabel, Ink);
            L(new Rect(x + 240f, y, 170f, 40f), b, sRight, Ink);
            L(new Rect(x + 420f, y, 160f, 40f), c, sRight, new Color(0.22f, 0.52f, 0.25f));
        }

        void DrawGameOver(GameManager gm, float W, float H)
        {
            float cx = W * 0.5f;
            Dim(W, H, 0.55f);
            GUI.Box(new Rect(cx - 330f, 40f, 660f, 650f), GUIContent.none, sPanel);
            L(new Rect(cx - 300f, 58f, 600f, 90f), "FIM DE JOGO", sTitle2, Ink);

            float x = cx - 290f;
            Row(x, 160f, "Distância", Mathf.FloorToInt(gm.Meters) + " m", "+" + gm.DistancePoints);
            Row(x, 206f, "Moedas", gm.CoinsCollected.ToString(), "+" + gm.CoinPoints);
            Row(x, 252f, "Inimigos", gm.Kills.ToString(), "+" + gm.KillPoints);

            GUI.color = Ink;
            GUI.DrawTexture(new Rect(x, 306f, 580f, 3f), Texture2D.whiteTexture);
            GUI.color = Color.white;

            L(new Rect(x, 318f, 260f, 70f), "TOTAL", sLabel, Ink);
            L(new Rect(x + 180f, 314f, 400f, 78f), gm.TotalScore.ToString(), sBigRight, Ink);

            if (gm.NewRecord)
            {
                float pulse = 0.92f + Mathf.Sin(Time.unscaledTime * 6f) * 0.08f;
                RotateGui(-2f, new Vector2(cx, 420f));
                L(new Rect(cx - 250f, 396f, 500f, 48f), "NOVO RECORDE!", sCenter, new Color(0.95f, 0.50f, 0.10f, pulse));
                ResetGui();
            }
            else
            {
                L(new Rect(cx - 250f, 396f, 500f, 48f), "Recorde: " + gm.PrevBest, sCenter, Ink);
            }

            L(new Rect(cx - 280f, 446f, 560f, 40f), "Moedas ganhas: +" + gm.CoinsEarned + "   (total " + SaveData.Coins + ")", sCenter, new Color(0.75f, 0.52f, 0.05f));

            if (GUI.Button(new Rect(cx - 200f, 510f, 400f, 70f), "JOGAR DE NOVO  (R)", sButton))
            {
                Sfx.Click();
                gm.StartRun();
            }
            if (GUI.Button(new Rect(cx - 200f, 596f, 195f, 60f), "LOJA  (S)", sButtonSmall)) gm.OpenShop(GameState.GameOver);
            if (GUI.Button(new Rect(cx + 5f, 596f, 195f, 60f), "MENU  (Esc)", sButtonSmall)) gm.GoMenu();
        }

        // ---------------- Loja ----------------
        void DrawShop(GameManager gm, float W, float H)
        {
            float cx = W * 0.5f;
            Dim(W, H, 0.7f);
            GUI.Box(new Rect(cx - 470f, 24f, 940f, 672f), GUIContent.none, sPanel);
            L(new Rect(cx - 440f, 40f, 560f, 80f), "LOJA DE UPGRADES", sTitle2, Ink);
            GUI.DrawTexture(new Rect(cx + 150f, 62f, 36f, 36f), SketchArt.CoinTex);
            L(new Rect(cx + 190f, 56f, 240f, 48f), SaveData.Coins.ToString(), sRight, new Color(0.75f, 0.52f, 0.05f));

            for (int i = 0; i < Upgrades.All.Length; i++)
            {
                UpgradeDef d = Upgrades.All[i];
                float y = 130f + i * 80f;
                int lvl = d.Level;

                L(new Rect(cx - 430f, y, 420f, 36f), d.Name, sLabel, Ink);
                L(new Rect(cx - 430f, y + 34f, 560f, 28f), d.Desc, sSmall, new Color(0.35f, 0.35f, 0.40f));

                // níveis
                for (int k = 0; k < d.MaxLevel; k++)
                {
                    GUI.color = k < lvl ? new Color(1f, 0.78f, 0.18f) : new Color(0f, 0f, 0f, 0.15f);
                    GUI.DrawTexture(new Rect(cx + 120f + k * 26f, y + 20f, 20f, 20f), Texture2D.whiteTexture);
                }
                GUI.color = Color.white;

                bool max = d.IsMax;
                bool can = Upgrades.CanBuy(d);
                GUI.enabled = can;
                string label = max ? "MÁXIMO" : "COMPRAR " + d.NextCost;
                if (GUI.Button(new Rect(cx + 258f, y + 4f, 195f, 56f), label, sButtonSmall))
                {
                    if (Upgrades.TryBuy(d)) Sfx.Buy();
                }
                GUI.enabled = true;
            }

            if (GUI.Button(new Rect(cx - 140f, 628f, 280f, 56f), "VOLTAR  (Esc)", sButtonSmall)) gm.CloseShop();
            if (Application.isEditor || Debug.isDebugBuild)
                L(new Rect(cx - 440f, 650f, 300f, 24f), "F9: +500 moedas (teste)", sSmall, new Color(0.35f, 0.35f, 0.40f));
        }

        // ---------------- Textos flutuantes (+10, +50, nomes dos poderes) ----------------
        void DrawFloaters(GameManager gm)
        {
            Camera cam = gm.Cam != null ? gm.Cam.Cam : null;
            if (cam == null) return;
            for (int i = 0; i < floaters.Count; i++)
            {
                Floater f = floaters[i];
                Vector3 sp = cam.WorldToScreenPoint(f.World + Vector3.up * (f.Age * 1.1f));
                if (sp.z < 0f) continue;
                float gx = sp.x / scale;
                float gy = (Screen.height - sp.y) / scale;
                float k = f.Age / FloaterLife;
                float a = 1f - k * k;
                L(new Rect(gx - 100f + 1.5f, gy - 20f + 1.5f, 200f, 40f), f.Text, sFloater, new Color(0.1f, 0.1f, 0.15f, a * 0.5f));
                Color c = f.Color;
                c.a = a;
                L(new Rect(gx - 100f, gy - 20f, 200f, 40f), f.Text, sFloater, c);
            }
        }
    }
}
