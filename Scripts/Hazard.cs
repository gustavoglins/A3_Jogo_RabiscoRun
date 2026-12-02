using UnityEngine;

namespace SketchRunner
{
    public sealed class Hazard : WorldItem
    {
        const float SpikeHeight = 0.625f;

        /// Fileira de espinhos com "count" unidades de largura, apoiada em yTop.
        public static Hazard CreateSpikes(Transform parent, float xCenter, float yTop, int count)
        {
            var go = new GameObject("Spikes");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(xCenter, yTop + SpikeHeight * 0.5f, 0f);
            var bc = go.AddComponent<BoxCollider2D>();
            bc.isTrigger = true;
            bc.size = new Vector2(Mathf.Max(0.5f, count - 0.35f), 0.4f);
            bc.offset = new Vector2(0f, -0.05f);
            var h = go.AddComponent<Hazard>();
            SketchRenderer.Attach(go, SketchArt.SpikesArt, new Vector2(count, SpikeHeight), 3, true);
            return h;
        }

        public override void OnPlayerTouch(PlayerController p)
        {
            p.TakeHit();
        }
    }
}
