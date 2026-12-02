using UnityEngine;

namespace SketchRunner
{
    /// Um "kit" de arte: vários quadros (a "tremida" do lápis) + a cor da caixa de colisão.
    public sealed class ArtSet
    {
        public readonly Sprite[] Frames;
        public readonly Color BoxColor;
        public readonly bool Tiled; // true = desenha repetindo/esticando até o tamanho pedido

        public ArtSet(Sprite[] frames, Color boxColor, bool tiled)
        {
            Frames = frames; BoxColor = boxColor; Tiled = tiled;
        }
    }

    /// Toda a arte do jogo é desenhada por código (lápis + recortes de papel), sem arquivos de imagem.
    /// Para usar arte sua depois, troque os Sprites dentro dos ArtSets abaixo.
    public static class SketchArt
    {
        const float PPU = 64f;
        static bool ready;

        public static Sprite Box;                       // quadrado branco 1x1 (caixas de colisão)
        public static ArtSet[] PlayerArt;               // 0 parado, 1 e 2 correndo, 3 pulando
        public static ArtSet SlabArt, StripArt, EraserArt, SpikesArt, WalkerArt, FlyerArt, CoinArt, RingArt;
        public static ArtSet[] IconArt;                 // um por PowerType
        public static Sprite LinesTile, DoodleTile;
        public static Texture2D PanelTex, ButtonTex, ButtonHotTex;

        public static void Reset() { ready = false; }

        public static Texture2D IconTex(PowerType t) { return IconArt[(int)t].Frames[0].texture; }
        public static Texture2D CoinTex { get { return CoinArt.Frames[0].texture; } }

        static Sprite[] Three(System.Func<int, Sprite> build)
        {
            return new[] { build(0), build(1), build(2) };
        }

        public static void Init()
        {
            if (ready) return;
            ready = true;

            // quadradinho branco
            var bt = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var white = new Color32[16];
            for (int i = 0; i < 16; i++) white[i] = new Color32(255, 255, 255, 255);
            bt.SetPixels32(white);
            bt.filterMode = FilterMode.Point;
            bt.Apply(false, false);
            Box = Sprite.Create(bt, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f, 0, SpriteMeshType.FullRect, new Vector4(1, 1, 1, 1));

            PlayerArt = new ArtSet[4];
            for (int p = 0; p < 4; p++)
            {
                int pose = p;
                PlayerArt[p] = new ArtSet(Three(v => PlayerSprite(pose, v)), new Color(0.40f, 0.60f, 1f, 0.85f), false);
            }

            SlabArt = new ArtSet(
                Three(v => SlabSprite(v, new Color(0.62f, 0.82f, 0.52f), new Color(0.87f, 0.74f, 0.55f), new Color(0.66f, 0.50f, 0.32f, 0.6f), 100)),
                new Color(0.65f, 0.50f, 0.30f, 0.9f), true);
            StripArt = new ArtSet(
                Three(v => SlabSprite(v, new Color(1f, 0.72f, 0.80f), new Color(1f, 0.88f, 0.91f), new Color(0.9f, 0.6f, 0.7f, 0.5f), 200)),
                new Color(1f, 0.6f, 0.7f, 0.9f), true);
            EraserArt = new ArtSet(
                Three(v => SlabSprite(v, new Color(0.98f, 0.62f, 0.68f), new Color(0.98f, 0.74f, 0.78f), new Color(0.95f, 0.5f, 0.6f, 0.6f), 300)),
                new Color(1f, 0.55f, 0.65f, 0.6f), true);

            SpikesArt = new ArtSet(Three(SpikesSprite), new Color(0.95f, 0.2f, 0.2f, 0.9f), true);
            WalkerArt = new ArtSet(Three(WalkerSprite), new Color(0.7f, 0.2f, 0.5f, 0.9f), false);
            FlyerArt = new ArtSet(Three(FlyerSprite), new Color(0.45f, 0.3f, 0.7f, 0.9f), false);
            CoinArt = new ArtSet(Three(CoinSprite), new Color(1f, 0.85f, 0.2f, 0.95f), false);
            RingArt = new ArtSet(new[] { RingSprite() }, new Color(0.3f, 0.6f, 1f, 0.35f), false);

            IconArt = new ArtSet[5];
            for (int t = 0; t < 5; t++)
            {
                int tt = t;
                IconArt[t] = new ArtSet(new[] { IconSprite(tt) }, PowerInfo.Colors[tt], false);
            }

            LinesTile = LinesSprite();
            DoodleTile = DoodleSprite();
            PanelTex = PanelTexture();
            ButtonTex = ButtonTexture(new Color(0.99f, 0.88f, 0.46f), 5);
            ButtonHotTex = ButtonTexture(new Color(1f, 0.80f, 0.34f), 6);
        }

        // ------------------------------------------------------------------
        // Personagem (recorte de papel): 64x80 px
        // ------------------------------------------------------------------
        static Sprite PlayerSprite(int pose, int v)
        {
            var c = new SketchCanvas(64, 80, 1000 + pose * 31 + v * 7);
            Color ink = GameConfig.Pencil;
            Color blue = new Color(0.42f, 0.62f, 0.95f);
            Color skin = new Color(1f, 0.93f, 0.82f);
            Color red = new Color(0.93f, 0.33f, 0.33f);

            Vector2 hipL = new Vector2(27, 27), hipR = new Vector2(37, 27);
            Vector2 footL, footR, handL, handR;
            switch (pose)
            {
                case 1:
                    footL = new Vector2(45, 9); footR = new Vector2(20, 14);
                    handL = new Vector2(14, 41); handR = new Vector2(50, 35);
                    break;
                case 2:
                    footL = new Vector2(21, 13); footR = new Vector2(44, 8);
                    handL = new Vector2(15, 34); handR = new Vector2(52, 42);
                    break;
                case 3:
                    footL = new Vector2(22, 14); footR = new Vector2(42, 17);
                    handL = new Vector2(11, 56); handR = new Vector2(53, 56);
                    break;
                default:
                    footL = new Vector2(27, 6); footR = new Vector2(37, 6);
                    handL = new Vector2(15, 31); handR = new Vector2(49, 31);
                    break;
            }

            // pernas e braços (atrás do corpo)
            c.Sketch(hipL, footL, 3.4f, ink, 1f);
            c.Sketch(hipR, footR, 3.4f, ink, 1f);
            c.Sketch(new Vector2(21, 43), handL, 3f, ink, 1f);
            c.Sketch(new Vector2(43, 43), handR, 3f, ink, 1f);

            // corpo
            var body = new[] { new Vector2(19, 25), new Vector2(45, 25), new Vector2(47, 46), new Vector2(17, 46) };
            c.FillPoly(body, blue);
            c.SketchPoly(body, true, 2.6f, ink, 1f, 2);

            // cachecol
            var scarf = new[] { new Vector2(17, 44), new Vector2(47, 44), new Vector2(48, 50), new Vector2(16, 50) };
            c.FillPoly(scarf, red);
            c.SketchPoly(scarf, true, 2.2f, ink, 0.8f);

            // cabeça
            c.FillEllipse(32, 61, 15, 14, skin);
            c.SketchCircle(32, 61, 14.5f, 2.6f, ink, 0.9f, 2);

            // chapéu de papel
            var hat = new[] { new Vector2(17, 67), new Vector2(47, 67), new Vector2(32, 79) };
            c.FillPoly(hat, red);
            c.SketchPoly(hat, true, 2.4f, ink, 0.8f);

            // rosto
            c.FillDisc(27, 62, 1.9f, ink);
            c.FillDisc(37, 62, 1.9f, ink);
            c.Sketch(new Vector2(28, 55), new Vector2(36, 55), 1.8f, ink, 0.5f);

            return c.ToSprite(PPU);
        }

        // ------------------------------------------------------------------
        // Plataforma de papel (Tiled com bordas): 128x128, borda de 24 px.
        // O miolo [24,104) se repete; o desenho é periódico (período 80 px) para emendar sem costura.
        // ------------------------------------------------------------------
        static void WobbleH(SketchCanvas c, float y, float x0, float x1, float amp, int k, float w, Color col)
        {
            int n = Mathf.CeilToInt((x1 - x0) / 4f);
            Vector2 prev = Vector2.zero;
            for (int i = 0; i <= n; i++)
            {
                float x = Mathf.Lerp(x0, x1, i / (float)n);
                Vector2 p = new Vector2(x, y + amp * Mathf.Sin(2f * Mathf.PI * k * (x - 24f) / 80f));
                if (i > 0) c.Line(prev, p, w, col);
                prev = p;
            }
        }

        static void WobbleV(SketchCanvas c, float x, float y0, float y1, float amp, int k, float w, Color col)
        {
            int n = Mathf.CeilToInt((y1 - y0) / 4f);
            Vector2 prev = Vector2.zero;
            for (int i = 0; i <= n; i++)
            {
                float y = Mathf.Lerp(y0, y1, i / (float)n);
                Vector2 p = new Vector2(x + amp * Mathf.Sin(2f * Mathf.PI * k * (y - 24f) / 80f), y);
                if (i > 0) c.Line(prev, p, w, col);
                prev = p;
            }
        }

        static Sprite SlabSprite(int v, Color top, Color body, Color hatch, int seed)
        {
            var c = new SketchCanvas(128, 128, seed + v * 17);
            Color ink = GameConfig.Pencil;

            c.FillRect(0, 0, 128, 128, body);

            // faixa de cima, com borda ondulada que fica toda dentro da borda superior (y >= 104)
            for (int x = 0; x < 128; x++)
            {
                float yb = 109f + 2.5f * Mathf.Sin(2f * Mathf.PI * 5f * (x - 24) / 80f);
                c.FillRect(x, yb, x + 1, 128, top);
            }

            // hachura diagonal no miolo (espaçamento 16 divide 80 => emenda perfeita); muda de fase a cada quadro
            c.SetClip(24, 24, 104, 104);
            float shift = v * 5f;
            for (float b = -96f + shift; b < 112f; b += 16f)
                c.Line(new Vector2(-8f, -8f + b), new Vector2(136f, 136f + b), 1.8f, hatch);
            c.ResetClip();

            // linha da faixa de cima
            Vector2 prev = Vector2.zero;
            for (int x = 0; x <= 128; x += 2)
            {
                Vector2 p = new Vector2(x, 109f + 2.5f * Mathf.Sin(2f * Mathf.PI * 5f * (x - 24) / 80f));
                if (x > 0) c.Line(prev, p, 1.8f, new Color(ink.r, ink.g, ink.b, 0.7f));
                prev = p;
            }

            // contorno a lápis (traço duplo)
            for (int pass = 0; pass < 2; pass++)
            {
                int k = 1 + (v + pass) % 3;
                float amp = (((v + pass) % 2 == 0) ? 1f : -1f) * (pass == 0 ? 1.3f : 1.8f);
                float w = pass == 0 ? 3.2f : 1.6f;
                Color col = pass == 0 ? ink : new Color(ink.r, ink.g, ink.b, 0.55f);
                float off = pass * 0.8f;
                WobbleH(c, 124.5f - off, 3f, 125f, amp, k, w, col);
                WobbleH(c, 3.5f + off, 3f, 125f, -amp, k, w, col);
                WobbleV(c, 3.5f + off, 3f, 125f, amp, k, w, col);
                WobbleV(c, 124.5f - off, 3f, 125f, -amp, k, w, col);
            }

            return c.ToSprite(PPU, new Vector4(24, 24, 24, 24));
        }

        // ------------------------------------------------------------------
        // Espinhos: 64x40 (1 unidade de largura), repetido na horizontal
        // ------------------------------------------------------------------
        static Sprite SpikesSprite(int v)
        {
            var c = new SketchCanvas(64, 40, 4100 + v * 13);
            Color ink = GameConfig.Pencil;
            Color fill = new Color(0.96f, 0.46f, 0.40f);
            for (int i = 0; i < 2; i++)
            {
                float x0 = 2f + i * 31f, x1 = x0 + 29f;
                float ax = (x0 + x1) * 0.5f + c.Rnd(-1.5f, 1.5f);
                float ay = 37f - c.Rnd(0f, 2f);
                var tri = new[] { new Vector2(x0, 3f), new Vector2(x1, 3f), new Vector2(ax, ay) };
                c.FillPoly(tri, fill);
                c.Sketch(new Vector2(ax - 4f, 9f), new Vector2(ax + 1f, 24f), 1.6f, new Color(1f, 1f, 1f, 0.5f), 0.5f);
                c.SketchPoly(tri, true, 2.6f, ink, 0.9f, 2);
            }
            c.Sketch(new Vector2(0f, 3f), new Vector2(64f, 3f), 2.4f, ink, 0.6f);
            return c.ToSprite(PPU);
        }

        // ------------------------------------------------------------------
        // Rabisco andarilho: 56x56
        // ------------------------------------------------------------------
        static Sprite WalkerSprite(int v)
        {
            var c = new SketchCanvas(56, 56, 2000 + v * 19);
            Color ink = GameConfig.Pencil;
            Color scrib = new Color(0.78f, 0.22f, 0.45f, 0.75f);
            c.FillDisc(28, 30, 21f, new Color(1f, 0.86f, 0.90f));
            for (int i = 0; i < 18; i++)
            {
                float a1 = c.Rnd(0f, 6.283f), a2 = c.Rnd(0f, 6.283f);
                var p1 = new Vector2(28f + Mathf.Cos(a1) * 19f, 30f + Mathf.Sin(a1) * 19f);
                var p2 = new Vector2(28f + Mathf.Cos(a2) * 19f, 30f + Mathf.Sin(a2) * 19f);
                c.Line(p1, p2, 1.5f, scrib);
            }
            c.SketchCircle(28, 30, 21f, 2.6f, ink, 1.4f, 2);
            // olhos bravos
            c.FillDisc(20, 33, 5.2f, Color.white);
            c.FillDisc(36, 33, 5.2f, Color.white);
            c.SketchCircle(20, 33, 5.2f, 1.6f, ink, 0.4f);
            c.SketchCircle(36, 33, 5.2f, 1.6f, ink, 0.4f);
            c.FillDisc(21.5f, 32f, 2.1f, ink);
            c.FillDisc(34.5f, 32f, 2.1f, ink);
            c.Sketch(new Vector2(13, 41), new Vector2(24, 38), 2.2f, ink, 0.4f);
            c.Sketch(new Vector2(43, 41), new Vector2(32, 38), 2.2f, ink, 0.4f);
            // pezinhos
            c.Sketch(new Vector2(18, 9), new Vector2(18, 3), 2.6f, ink, 0.5f);
            c.Sketch(new Vector2(38, 9), new Vector2(38, 3), 2.6f, ink, 0.5f);
            return c.ToSprite(PPU);
        }

        // ------------------------------------------------------------------
        // Rabisco voador (bate as asas a cada quadro): 72x48
        // ------------------------------------------------------------------
        static Sprite FlyerSprite(int v)
        {
            var c = new SketchCanvas(72, 48, 3000 + v * 23);
            Color ink = GameConfig.Pencil;
            Color wing = new Color(0.86f, 0.82f, 0.96f);
            Color bodyC = new Color(0.38f, 0.28f, 0.55f);
            float tipY = v == 0 ? 44f : (v == 1 ? 30f : 8f);
            var wl = new[] { new Vector2(28, 22), new Vector2(28, 32), new Vector2(3, tipY) };
            var wr = new[] { new Vector2(44, 22), new Vector2(44, 32), new Vector2(69, tipY) };
            c.FillPoly(wl, wing);
            c.FillPoly(wr, wing);
            c.SketchPoly(wl, true, 2.2f, ink, 0.8f);
            c.SketchPoly(wr, true, 2.2f, ink, 0.8f);
            c.FillDisc(36, 24, 13f, bodyC);
            for (int i = 0; i < 8; i++)
            {
                float a1 = c.Rnd(0f, 6.283f), a2 = c.Rnd(0f, 6.283f);
                var p1 = new Vector2(36f + Mathf.Cos(a1) * 11f, 24f + Mathf.Sin(a1) * 11f);
                var p2 = new Vector2(36f + Mathf.Cos(a2) * 11f, 24f + Mathf.Sin(a2) * 11f);
                c.Line(p1, p2, 1.3f, new Color(1f, 1f, 1f, 0.35f));
            }
            c.SketchCircle(36, 24, 13f, 2.6f, ink, 1f, 2);
            c.FillDisc(31, 27, 3.6f, Color.white);
            c.FillDisc(41, 27, 3.6f, Color.white);
            c.FillDisc(31.5f, 26.5f, 1.6f, ink);
            c.FillDisc(40.5f, 26.5f, 1.6f, ink);
            c.Sketch(new Vector2(27, 32), new Vector2(34, 30), 1.8f, ink, 0.3f);
            c.Sketch(new Vector2(45, 32), new Vector2(38, 30), 1.8f, ink, 0.3f);
            return c.ToSprite(PPU);
        }

        // ------------------------------------------------------------------
        // Moeda: 40x40
        // ------------------------------------------------------------------
        static Sprite CoinSprite(int v)
        {
            var c = new SketchCanvas(40, 40, 4000 + v * 29);
            Color ink = GameConfig.Pencil;
            Color amber = new Color(0.82f, 0.58f, 0.08f);
            c.FillDisc(20, 20, 16.5f, new Color(1f, 0.84f, 0.28f));
            c.SketchCircle(20, 20, 12f, 1.8f, amber, 0.6f);
            c.Sketch(new Vector2(20, 14), new Vector2(20, 26), 2.2f, amber, 0.5f);
            c.SketchCircle(20, 20, 16.5f, 2.6f, ink, 0.9f, 2);
            return c.ToSprite(PPU);
        }

        // ------------------------------------------------------------------
        // Bolha do escudo: 96x96
        // ------------------------------------------------------------------
        static Sprite RingSprite()
        {
            var c = new SketchCanvas(96, 96, 4900);
            c.FillDisc(48, 48, 44f, new Color(0.55f, 0.78f, 1f, 0.22f));
            c.SketchCircle(48, 48, 43f, 3f, new Color(0.30f, 0.58f, 0.95f, 0.9f), 1f, 2);
            return c.ToSprite(PPU);
        }

        // ------------------------------------------------------------------
        // Ícones dos poderes (adesivos): 48x48
        // ------------------------------------------------------------------
        static Sprite IconSprite(int t)
        {
            var c = new SketchCanvas(48, 48, 5000 + t);
            Color ink = GameConfig.Pencil;
            Color pc = PowerInfo.Colors[t];
            c.FillDisc(24, 24, 22f, new Color(1f, 0.99f, 0.95f));

            switch (t)
            {
                case 0: // escudo
                {
                    var s = new[] { new Vector2(14, 36), new Vector2(34, 36), new Vector2(34, 24), new Vector2(24, 9), new Vector2(14, 24) };
                    c.FillPoly(s, pc);
                    c.SketchPoly(s, true, 2.2f, ink, 0.6f);
                    c.Sketch(new Vector2(24, 13), new Vector2(24, 33), 1.8f, Color.white, 0.3f);
                    break;
                }
                case 1: // aviãozinho de papel
                {
                    var w1 = new[] { new Vector2(9, 24), new Vector2(40, 27), new Vector2(16, 36) };
                    var w2 = new[] { new Vector2(9, 24), new Vector2(40, 27), new Vector2(16, 14) };
                    c.FillPoly(w1, Color.white);
                    c.FillPoly(w2, pc);
                    c.SketchPoly(w1, true, 2.2f, ink, 0.5f);
                    c.SketchPoly(w2, true, 2.2f, ink, 0.5f);
                    break;
                }
                case 2: // ímã
                {
                    Vector2 prev = Vector2.zero;
                    for (int i = 0; i <= 16; i++)
                    {
                        float a = Mathf.Lerp(200f, -20f, i / 16f) * Mathf.Deg2Rad;
                        Vector2 p = new Vector2(24f + Mathf.Cos(a) * 10f, 24f + Mathf.Sin(a) * 10f);
                        if (i > 0) c.Line(prev, p, 7f, (i <= 2 || i >= 15) ? Color.white : pc, 0.15f);
                        prev = p;
                    }
                    break;
                }
                case 3: // estrela
                {
                    var st = new Vector2[10];
                    for (int i = 0; i < 10; i++)
                    {
                        float r = (i % 2 == 0) ? 15f : 6.5f;
                        float a = (90f + i * 36f) * Mathf.Deg2Rad;
                        st[i] = new Vector2(24f + Mathf.Cos(a) * r, 24f + Mathf.Sin(a) * r);
                    }
                    c.FillPoly(st, pc);
                    c.SketchPoly(st, true, 2.2f, ink, 0.5f);
                    break;
                }
                default: // raio (turbo)
                {
                    var bolt = new[] { new Vector2(28, 40), new Vector2(14, 23), new Vector2(22, 23), new Vector2(18, 8), new Vector2(34, 27), new Vector2(26, 27) };
                    c.FillPoly(bolt, pc);
                    c.SketchPoly(bolt, true, 2.2f, ink, 0.5f);
                    break;
                }
            }

            c.SketchCircle(24, 24, 22f, 2.4f, new Color(pc.r * 0.6f, pc.g * 0.6f, pc.b * 0.6f), 0.7f);
            return c.ToSprite(PPU);
        }

        // ------------------------------------------------------------------
        // Papel pautado (tile 48x48 = 0.75 unidade)
        // ------------------------------------------------------------------
        static Sprite LinesSprite()
        {
            var c = new SketchCanvas(48, 48, 6000);
            c.Line(new Vector2(-4f, 24f), new Vector2(52f, 24f), 2.2f, new Color(0.45f, 0.62f, 0.92f, 0.55f), 0.15f);
            return c.ToSprite(PPU);
        }

        // ------------------------------------------------------------------
        // Rabiscos de fundo (tile 512x512 a 32 px/unidade = 16 unidades)
        // ------------------------------------------------------------------
        static Sprite DoodleSprite()
        {
            var c = new SketchCanvas(512, 512, 7000);
            Color[] cols =
            {
                new Color(0.17f, 0.17f, 0.23f, 0.20f),
                new Color(0.40f, 0.55f, 0.90f, 0.28f),
                new Color(0.90f, 0.40f, 0.40f, 0.26f),
                new Color(0.40f, 0.70f, 0.45f, 0.28f),
                new Color(0.95f, 0.72f, 0.20f, 0.32f)
            };
            for (int i = 0; i < 16; i++)
            {
                float x = c.Rnd(70f, 442f), y = c.Rnd(70f, 442f), s = c.Rnd(16f, 30f);
                Color col = cols[i % cols.Length];
                switch (i % 6)
                {
                    case 0: // estrela
                    {
                        var pts = new Vector2[5];
                        for (int k = 0; k < 5; k++)
                        {
                            float a = (90f + k * 144f) * Mathf.Deg2Rad;
                            pts[k] = new Vector2(x + Mathf.Cos(a) * s, y + Mathf.Sin(a) * s);
                        }
                        c.SketchPoly(pts, true, 2.4f, col, 1f);
                        break;
                    }
                    case 1: // espiral
                    {
                        Vector2 prev = new Vector2(x, y);
                        for (int k = 1; k <= 40; k++)
                        {
                            float a = k * 0.4f;
                            float r = a * s * 0.07f;
                            Vector2 p = new Vector2(x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r);
                            c.Line(prev, p, 2.4f, col);
                            prev = p;
                        }
                        break;
                    }
                    case 2: // nuvem
                    {
                        c.SketchCircle(x - s * 0.8f, y, s * 0.55f, 2.4f, col, 1f);
                        c.SketchCircle(x, y + s * 0.2f, s * 0.8f, 2.4f, col, 1f);
                        c.SketchCircle(x + s * 0.9f, y, s * 0.5f, 2.4f, col, 1f);
                        break;
                    }
                    case 3: // sol
                    {
                        c.SketchCircle(x, y, s * 0.5f, 2.4f, col, 0.8f);
                        for (int k = 0; k < 8; k++)
                        {
                            float a = k * 45f * Mathf.Deg2Rad;
                            Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                            c.Sketch(new Vector2(x, y) + d * s * 0.75f, new Vector2(x, y) + d * s * 1.1f, 2.4f, col, 0.6f);
                        }
                        break;
                    }
                    case 4: // seta
                    {
                        Vector2 a0 = new Vector2(x - s, y), a1 = new Vector2(x + s, y + s * 0.3f);
                        c.Sketch(a0, a1, 2.4f, col, 1f);
                        c.Sketch(a1, a1 + new Vector2(-s * 0.4f, s * 0.35f), 2.4f, col, 0.5f);
                        c.Sketch(a1, a1 + new Vector2(-s * 0.45f, -s * 0.25f), 2.4f, col, 0.5f);
                        break;
                    }
                    default: // rabisco ondulado
                    {
                        Vector2 prev = new Vector2(x - s * 1.2f, y);
                        for (int k = 1; k <= 24; k++)
                        {
                            float t = k / 24f;
                            Vector2 p = new Vector2(x - s * 1.2f + t * s * 2.4f, y + Mathf.Sin(t * 6.283f * 2f) * s * 0.3f);
                            c.Line(prev, p, 2.4f, col);
                            prev = p;
                        }
                        break;
                    }
                }
            }
            return c.ToSprite(32f);
        }

        // ------------------------------------------------------------------
        // Texturas da interface (IMGUI)
        // ------------------------------------------------------------------
        static Texture2D PanelTexture()
        {
            var c = new SketchCanvas(96, 96, 8100);
            c.FillRect(2, 2, 94, 94, new Color(0.995f, 0.975f, 0.925f));
            var r = new[] { new Vector2(3, 3), new Vector2(93, 3), new Vector2(93, 93), new Vector2(3, 93) };
            c.SketchPoly(r, true, 3f, GameConfig.Pencil, 1.4f, 2);
            return c.ToTexture();
        }

        static Texture2D ButtonTexture(Color fill, int seed)
        {
            var c = new SketchCanvas(64, 48, 8200 + seed);
            c.FillRect(2, 2, 62, 46, fill);
            var r = new[] { new Vector2(3, 3), new Vector2(61, 3), new Vector2(61, 45), new Vector2(3, 45) };
            c.SketchPoly(r, true, 3f, GameConfig.Pencil, 1.2f, 2);
            return c.ToTexture();
        }
    }
}
