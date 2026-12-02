using System.Collections.Generic;
using UnityEngine;

namespace SketchRunner
{
    /// Gera a fase infinita à frente do jogador e apaga o que ficou para trás.
    /// Os vãos e degraus são calculados a partir do pulo real (GameConfig.MaxGap / MaxStepUp),
    /// então toda plataforma gerada é alcançável.
    public sealed class LevelGenerator : MonoBehaviour
    {
        sealed class Item
        {
            public GameObject Go;
            public float Right;
        }

        readonly List<Item> items = new List<Item>();
        Transform root;
        float cursorX, cursorY;         // borda direita e topo da última plataforma
        float lastCenterX, lastTop;     // centro e topo da última plataforma criada
        float lastPowerX;

        float Difficulty { get { return Mathf.Clamp01(cursorX / GameConfig.DifficultyDistance); } }

        public void Begin(Transform parent)
        {
            root = parent;
            Platform(-14f, 28f, 0f, false); // chão inicial comprido e sem perigos
            cursorX = 14f;
            cursorY = 0f;
            lastPowerX = 0f;
            CoinRow(4f, 10f, 1.2f);
        }

        void Update()
        {
            var gm = GameManager.I;
            if (gm == null || gm.Player == null) return;

            float ahead = gm.Player.transform.position.x + 38f;
            int guard = 0;
            while (cursorX < ahead && guard++ < 24) SpawnChunk();

            float behind = gm.Cam.Left - 10f;
            for (int i = items.Count - 1; i >= 0; i--)
            {
                if (items[i].Go == null) { items.RemoveAt(i); continue; }
                if (items[i].Right < behind)
                {
                    Destroy(items[i].Go);
                    items.RemoveAt(i);
                }
            }
        }

        // ------------------------------------------------------------------
        void SpawnChunk()
        {
            float d = Difficulty;
            float wFlat = 3f, wStairs = 1.6f, wFloat = 1.2f + 2f * d;
            float r = Random.value * (wFlat + wStairs + wFloat);
            if (r < wFlat) ChunkFlat(d);
            else if (r < wFlat + wStairs) ChunkStairs(d);
            else ChunkFloaters(d);
            MaybePower();
        }

        /// Chão comprido com um vão antes; pode ter espinhos, inimigo ou moedas.
        void ChunkFlat(float d)
        {
            float y = PickTop(Random.Range(-1.6f, 1.6f));
            float gap = PickGap(y - cursorY, d);
            float w = Random.Range(5.5f, 11f);
            float x = cursorX + gap;

            if (gap > 2f && Random.value < 0.6f) CoinArc(cursorX, gap, cursorY, y);
            Platform(x, w, y, false);
            Decorate(x, w, y, d);

            cursorX = x + w;
            cursorY = y;
        }

        /// Sequência de degraus subindo ou descendo.
        void ChunkStairs(float d)
        {
            int n = Random.Range(3, 6);
            float dir = Random.value < 0.5f ? 1f : -1f;
            for (int i = 0; i < n; i++)
            {
                float y = PickTop(dir * Random.Range(0.8f, 1.5f));
                float gap = PickGap(y - cursorY, d) * 0.75f;
                float w = Random.Range(2.8f, 4.5f);
                float x = cursorX + gap;
                Platform(x, w, y, false);
                if (Random.value < 0.7f) PlaceCoin(x + w * 0.5f, y + 1.1f);
                cursorX = x + w;
                cursorY = y;
            }
        }

        /// Tirinhas de papel soltas (dá para atravessar por baixo) sobre um buraco.
        void ChunkFloaters(float d)
        {
            int n = Random.Range(3, 6);
            for (int i = 0; i < n; i++)
            {
                float y = PickTop(Random.Range(-1.4f, 1.6f));
                float gap = PickGap(y - cursorY, d);
                float w = Random.Range(2f, 3.2f);
                float x = cursorX + gap;
                Platform(x, w, y, true);
                PlaceCoin(x + w * 0.5f, y + 1.1f);
                if (i == n / 2 && d > 0.15f && Random.value < 0.6f)
                {
                    var e = Enemy.Create(root, Enemy.Kind.Flyer, new Vector3(x + w * 0.5f, y + 2.6f, 0f), 2.2f);
                    Register(e.gameObject, x + w + 3f);
                }
                cursorX = x + w;
                cursorY = y;
            }
        }

        /// Espinhos, inimigo ou moedas em cima de uma plataforma comprida.
        void Decorate(float x, float w, float y, float d)
        {
            float roll = Random.value;
            float spikeChance = 0.12f + 0.40f * d;
            float enemyChance = 0.18f + 0.30f * d;

            if (w >= 7f && roll < spikeChance)
            {
                int n = Random.Range(2, 4); // 2 ou 3 unidades de espinhos
                float maxStart = w - n - 2.5f;
                if (maxStart > 2.5f)
                {
                    float sx = x + Random.Range(2.5f, maxStart) + n * 0.5f;
                    var h = Hazard.CreateSpikes(root, sx, y, n);
                    Register(h.gameObject, sx + n);
                    CoinArc(sx - n * 0.5f - 0.5f, n + 1f, y, y);
                    return;
                }
            }

            if (w >= 6f && roll < spikeChance + enemyChance)
            {
                float range = Mathf.Max(1f, w * 0.5f - 1.2f);
                var e = Enemy.Create(root, Enemy.Kind.Walker, new Vector3(x + w * 0.5f, y + 0.4f, 0f), range);
                Register(e.gameObject, x + w);
                return;
            }

            if (Random.value < 0.55f) CoinRow(x + 1f, x + w - 1f, y + 1.1f);
        }

        void MaybePower()
        {
            if (cursorX < 40f) return;
            float chance = 0.10f * Upgrades.LuckMult;
            if (cursorX - lastPowerX > 160f) chance = 1f; // nunca fica muito tempo sem poder
            if (Random.value > chance) return;
            lastPowerX = cursorX;
            var pp = PowerPickup.Create(root, new Vector3(lastCenterX, lastTop + 1.7f, 0f), PickPower());
            Register(pp.gameObject, lastCenterX + 1f);
        }

        static PowerType PickPower()
        {
            float[] w = { 1.3f, 1f, 1f, 0.8f, 0.8f }; // escudo é um pouco mais comum
            float sum = 0f;
            for (int i = 0; i < w.Length; i++) sum += w[i];
            float r = Random.value * sum;
            for (int i = 0; i < w.Length; i++)
            {
                r -= w[i];
                if (r <= 0f) return (PowerType)i;
            }
            return PowerType.Shield;
        }

        // ------------------------------------------------------------------
        /// Topo da próxima plataforma: variação pedida + puxão leve para o meio, limitado pelo que o pulo alcança.
        float PickTop(float dyWanted)
        {
            const float mid = 1.8f;
            float y = cursorY + dyWanted + (mid - cursorY) * 0.12f;
            y = Mathf.Clamp(y, GameConfig.MinPlatformY, GameConfig.MaxPlatformY);
            y = Mathf.Min(y, cursorY + GameConfig.MaxStepUp);
            return y;
        }

        /// Vão (borda a borda) sempre menor que o máximo que o pulo atravessa; cresce com a dificuldade.
        float PickGap(float dy, float d)
        {
            float max = GameConfig.MaxGap(dy) * Mathf.Lerp(0.55f, 0.88f, d);
            float min = Mathf.Min(1.3f, max * 0.6f);
            return Random.Range(min, max);
        }

        void Register(GameObject go, float right)
        {
            items.Add(new Item { Go = go, Right = right });
        }

        GameObject Platform(float xLeft, float width, float yTop, bool strip)
        {
            float th = strip ? 0.75f : Random.Range(1.8f, 3f);
            var go = new GameObject(strip ? "Strip" : "Slab");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(xLeft + width * 0.5f, yTop - th * 0.5f, 0f);

            var bc = go.AddComponent<BoxCollider2D>();
            bc.size = new Vector2(width, th);
            if (strip)
            {
                bc.usedByEffector = true;
                var eff = go.AddComponent<PlatformEffector2D>();
                eff.useOneWay = true;
                eff.surfaceArc = 170f;
                eff.useSideFriction = false;
                eff.useSideBounce = false;
            }

            SketchRenderer.Attach(go, strip ? SketchArt.StripArt : SketchArt.SlabArt, new Vector2(width, th), 0, true);
            Register(go, xLeft + width);
            lastCenterX = xLeft + width * 0.5f;
            lastTop = yTop;
            return go;
        }

        void PlaceCoin(float x, float y)
        {
            var c = Coin.Create(root, new Vector3(x, y, 0f));
            Register(c.gameObject, x + 1f);
        }

        void CoinRow(float x0, float x1, float y)
        {
            int n = Mathf.Clamp(Mathf.FloorToInt((x1 - x0) / 0.9f) + 1, 1, 8);
            for (int i = 0; i < n; i++) PlaceCoin(x0 + i * 0.9f, y);
        }

        /// Arco de moedas sobre um vão (ou sobre espinhos), indo de yFrom até yTo.
        void CoinArc(float xStart, float width, float yFrom, float yTo)
        {
            int n = Mathf.Clamp(Mathf.RoundToInt(width / 0.9f) + 1, 3, 7);
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)(n - 1);
                float x = xStart + t * width;
                float y = Mathf.Lerp(yFrom, yTo, t) + 1.2f + Mathf.Sin(t * Mathf.PI) * 1.4f;
                PlaceCoin(x, y);
            }
        }
    }
}
