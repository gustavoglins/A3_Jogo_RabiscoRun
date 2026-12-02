using System.Collections.Generic;
using UnityEngine;

namespace SketchRunner
{
    /// Tela de pixels na CPU. Serve para desenhar a arte "a lápis" por código (sem imagens externas).
    /// Origem (0,0) no canto inferior esquerdo, igual ao Texture2D.
    public sealed class SketchCanvas
    {
        public readonly int W, H;
        readonly Color32[] px;
        readonly System.Random rng;
        readonly List<float> xs = new List<float>();
        int clipX0, clipY0, clipX1, clipY1;

        public SketchCanvas(int w, int h, int seed)
        {
            W = w;
            H = h;
            px = new Color32[w * h];
            rng = new System.Random(seed);
            // transparente, mas com a cor do papel: evita halo escuro no filtro bilinear
            var empty = new Color32(246, 241, 226, 0);
            for (int i = 0; i < px.Length; i++) px[i] = empty;
            ResetClip();
        }

        public void SetClip(int x0, int y0, int x1, int y1)
        {
            clipX0 = Mathf.Max(0, x0);
            clipY0 = Mathf.Max(0, y0);
            clipX1 = Mathf.Min(W, x1);
            clipY1 = Mathf.Min(H, y1);
        }

        public void ResetClip()
        {
            clipX0 = 0; clipY0 = 0; clipX1 = W; clipY1 = H;
        }

        public float Rnd() { return (float)rng.NextDouble(); }
        public float Rnd(float a, float b) { return a + (b - a) * (float)rng.NextDouble(); }

        static byte B(float v) { return (byte)Mathf.Clamp(Mathf.RoundToInt(v * 255f), 0, 255); }

        // mistura "alpha over" de um pixel
        void Plot(int x, int y, Color c, float a)
        {
            if (a <= 0f || x < clipX0 || y < clipY0 || x >= clipX1 || y >= clipY1) return;
            if (a > 1f) a = 1f;
            int i = y * W + x;
            Color32 d = px[i];
            float da = d.a / 255f;
            float oa = a + da * (1f - a);
            float k = da * (1f - a);
            px[i] = new Color32(
                B((c.r * a + d.r / 255f * k) / oa),
                B((c.g * a + d.g / 255f * k) / oa),
                B((c.b * a + d.b / 255f * k) / oa),
                B(oa));
        }

        // ---------------- preenchimentos ----------------

        public void FillRect(float x0, float y0, float x1, float y1, Color c)
        {
            int ix0 = Mathf.RoundToInt(x0), ix1 = Mathf.RoundToInt(x1);
            int iy0 = Mathf.RoundToInt(y0), iy1 = Mathf.RoundToInt(y1);
            for (int y = iy0; y < iy1; y++)
                for (int x = ix0; x < ix1; x++)
                    Plot(x, y, c, c.a);
        }

        public void FillPoly(Vector2[] p, Color c)
        {
            float minY = float.MaxValue, maxY = float.MinValue;
            for (int i = 0; i < p.Length; i++)
            {
                minY = Mathf.Min(minY, p[i].y);
                maxY = Mathf.Max(maxY, p[i].y);
            }
            int y0 = Mathf.Max(0, Mathf.FloorToInt(minY));
            int y1 = Mathf.Min(H - 1, Mathf.CeilToInt(maxY));
            for (int y = y0; y <= y1; y++)
            {
                float yc = y + 0.5f;
                xs.Clear();
                for (int i = 0; i < p.Length; i++)
                {
                    Vector2 a = p[i], b = p[(i + 1) % p.Length];
                    if ((a.y <= yc && b.y > yc) || (b.y <= yc && a.y > yc))
                    {
                        float t = (yc - a.y) / (b.y - a.y);
                        xs.Add(a.x + t * (b.x - a.x));
                    }
                }
                xs.Sort();
                for (int k = 0; k + 1 < xs.Count; k += 2)
                {
                    int xa = Mathf.RoundToInt(xs[k]);
                    int xb = Mathf.RoundToInt(xs[k + 1]);
                    for (int x = xa; x < xb; x++) Plot(x, y, c, c.a);
                }
            }
        }

        public void FillEllipse(float cx, float cy, float rx, float ry, Color c)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - rx - 1f));
            int x1 = Mathf.Min(W - 1, Mathf.CeilToInt(cx + rx + 1f));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - ry - 1f));
            int y1 = Mathf.Min(H - 1, Mathf.CeilToInt(cy + ry + 1f));
            float rmin = Mathf.Min(rx, ry);
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float dx = (x + 0.5f - cx) / rx;
                    float dy = (y + 0.5f - cy) / ry;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float cv = Mathf.Clamp01((1f - d) * rmin + 0.5f);
                    if (cv > 0f) Plot(x, y, c, c.a * cv);
                }
        }

        public void FillDisc(float cx, float cy, float r, Color c)
        {
            FillEllipse(cx, cy, r, r, c);
        }

        // ---------------- traços ----------------

        /// Linha reta com pontas arredondadas, suavizada, com leve "grão" de grafite.
        public void Line(Vector2 a, Vector2 b, float width, Color c, float grain = 0.3f)
        {
            float r = width * 0.5f;
            int x0 = Mathf.Max(clipX0, Mathf.FloorToInt(Mathf.Min(a.x, b.x) - r - 1f));
            int x1 = Mathf.Min(clipX1 - 1, Mathf.CeilToInt(Mathf.Max(a.x, b.x) + r + 1f));
            int y0 = Mathf.Max(clipY0, Mathf.FloorToInt(Mathf.Min(a.y, b.y) - r - 1f));
            int y1 = Mathf.Min(clipY1 - 1, Mathf.CeilToInt(Mathf.Max(a.y, b.y) + r + 1f));
            Vector2 ab = b - a;
            float len2 = ab.sqrMagnitude;
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                    float t = len2 > 0.0001f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / len2) : 0f;
                    float d = (p - (a + ab * t)).magnitude;
                    float cv = Mathf.Clamp01(r + 0.5f - d);
                    if (cv <= 0f) continue;
                    if (grain > 0f) cv *= 1f - grain * (float)rng.NextDouble();
                    Plot(x, y, c, c.a * cv);
                }
        }

        /// Linha "desenhada à mão": quebrada em pedacinhos com pequenos desvios.
        public void Sketch(Vector2 a, Vector2 b, float width, Color c, float jitter)
        {
            float len = Vector2.Distance(a, b);
            int n = Mathf.Max(1, Mathf.CeilToInt(len / 14f));
            Vector2 dir = b - a;
            Vector2 nrm = len > 0.001f ? new Vector2(-dir.y, dir.x) / len : Vector2.zero;
            Vector2 prev = a + nrm * Rnd(-jitter, jitter) * 0.5f;
            for (int i = 1; i <= n; i++)
            {
                float t = i / (float)n;
                float j = Rnd(-jitter, jitter) * (i == n ? 0.5f : 1f);
                Vector2 p = Vector2.Lerp(a, b, t) + nrm * j;
                Line(prev, p, width, c);
                prev = p;
            }
        }

        /// Contorno a lápis; com passes > 1 faz o traço duplo (aquele "riscado" de caderno).
        public void SketchPoly(Vector2[] p, bool closed, float width, Color c, float jitter, int passes = 1)
        {
            int n = closed ? p.Length : p.Length - 1;
            for (int pass = 0; pass < passes; pass++)
            {
                float w = pass == 0 ? width : width * 0.6f;
                for (int i = 0; i < n; i++) Sketch(p[i], p[(i + 1) % p.Length], w, c, jitter);
            }
        }

        public void SketchCircle(float cx, float cy, float r, float width, Color c, float jitter, int passes = 1)
        {
            for (int pass = 0; pass < passes; pass++)
            {
                int n = Mathf.Max(12, Mathf.CeilToInt(2f * Mathf.PI * r / 5f));
                float start = Rnd(0f, 6.283f);
                float over = Rnd(0f, 0.35f); // o lápis não fecha o círculo certinho
                float w = pass == 0 ? width : width * 0.6f;
                Vector2 prev = Vector2.zero;
                for (int i = 0; i <= n; i++)
                {
                    float a = start + (6.2832f + over) * i / n;
                    float rr = r + Rnd(-jitter, jitter);
                    Vector2 pt = new Vector2(cx + Mathf.Cos(a) * rr, cy + Mathf.Sin(a) * rr);
                    if (i > 0) Line(prev, pt, w, c);
                    prev = pt;
                }
            }
        }

        // ---------------- saída ----------------

        public Texture2D ToTexture()
        {
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            t.SetPixels32(px);
            t.filterMode = FilterMode.Bilinear;
            t.wrapMode = TextureWrapMode.Clamp;
            t.Apply(false, false);
            return t;
        }

        public Sprite ToSprite(float pixelsPerUnit)
        {
            return ToSprite(pixelsPerUnit, Vector4.zero);
        }

        /// border = (esquerda, baixo, direita, cima) em pixels, para Tiled/Sliced.
        public Sprite ToSprite(float pixelsPerUnit, Vector4 border)
        {
            Texture2D tex = ToTexture();
            return Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(0.5f, 0.5f), pixelsPerUnit, 0, SpriteMeshType.FullRect, border);
        }
    }
}
