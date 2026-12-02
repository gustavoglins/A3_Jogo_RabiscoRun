using UnityEngine;

namespace SketchRunner
{
    /// Relógio global da "tremida" do traço a lápis (troca de quadro ~8 vezes por segundo, mesmo pausado).
    public static class SketchClock
    {
        public static int Frame { get { return (int)(Time.unscaledTime * GameConfig.BoilFps); } }
    }

    /// Desenha um objeto do jogo: sprite de papel + sombra, alternando as variantes do traço.
    /// Com GameConfig.CollisionBoxesOnly = true vira só um retângulo colorido do tamanho do colisor.
    public sealed class SketchRenderer : MonoBehaviour
    {
        public Transform Visual { get; private set; }

        SpriteRenderer main, shadow;
        Sprite[] frames;
        Vector2 size;
        Color baseColor = Color.white;
        bool tiled;
        int offset, last = -1;

        public static SketchRenderer Attach(GameObject host, ArtSet set, Vector2 size, int order, bool withShadow = true)
        {
            var r = host.AddComponent<SketchRenderer>();
            r.Init(set, size, order, withShadow);
            return r;
        }

        void Init(ArtSet set, Vector2 sz, int order, bool withShadow)
        {
            size = sz;
            offset = Random.Range(0, 3);

            var art = new GameObject("Art");
            art.transform.SetParent(transform, false);
            Visual = art.transform;
            main = art.AddComponent<SpriteRenderer>();
            main.sortingOrder = order;

            if (GameConfig.CollisionBoxesOnly)
            {
                baseColor = set.BoxColor;
                main.sprite = SketchArt.Box;
                main.drawMode = SpriteDrawMode.Sliced;
                main.size = size;
                main.color = baseColor;
                return;
            }

            frames = set.Frames;
            tiled = set.Tiled;
            if (tiled)
            {
                main.drawMode = SpriteDrawMode.Tiled;
                main.tileMode = SpriteTileMode.Continuous;
            }

            if (withShadow)
            {
                var sh = new GameObject("Shadow");
                sh.transform.SetParent(transform, false);
                sh.transform.localPosition = new Vector3(0.09f, -0.09f, 0f);
                shadow = sh.AddComponent<SpriteRenderer>();
                shadow.sortingOrder = order - 1;
                shadow.color = new Color(0.10f, 0.10f, 0.20f, 0.20f);
                if (tiled)
                {
                    shadow.drawMode = SpriteDrawMode.Tiled;
                    shadow.tileMode = SpriteTileMode.Continuous;
                }
            }
            Apply(0);
        }

        void Apply(int idx)
        {
            last = idx;
            Sprite s = frames[idx];
            main.sprite = s;
            if (tiled) main.size = size;
            if (shadow != null)
            {
                shadow.sprite = s;
                if (tiled) shadow.size = size;
            }
        }

        void Update()
        {
            if (frames == null || frames.Length < 2) return;
            int idx = (SketchClock.Frame + offset) % frames.Length;
            if (idx != last) Apply(idx);
        }

        void LateUpdate()
        {
            // a sombra acompanha o "esmagar/esticar" e o espelhamento do desenho
            if (shadow != null && Visual != null) shadow.transform.localScale = Visual.localScale;
        }

        /// Troca o conjunto de quadros (ex.: poses do jogador).
        public void SetFrames(Sprite[] f)
        {
            if (GameConfig.CollisionBoxesOnly || f == null || f == frames) return;
            frames = f;
            Apply(Mathf.Max(0, last) % frames.Length);
        }

        public void SetAlpha(float a)
        {
            Color c = baseColor;
            c.a *= a;
            main.color = c;
        }
    }
}
