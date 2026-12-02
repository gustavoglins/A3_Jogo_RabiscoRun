using UnityEngine;

namespace SketchRunner
{
    public sealed class Coin : WorldItem
    {
        bool taken;
        float phase;
        SketchRenderer art;

        public static Coin Create(Transform parent, Vector3 pos)
        {
            var go = new GameObject("Coin");
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            MakeKinematic(go);
            var cc = go.AddComponent<CircleCollider2D>();
            cc.radius = 0.38f;
            cc.isTrigger = true;
            var c = go.AddComponent<Coin>();
            c.art = SketchRenderer.Attach(go, SketchArt.CoinArt, new Vector2(0.55f, 0.55f), 5, false);
            c.phase = Random.value * 6.28f;
            return c;
        }

        void Update()
        {
            if (taken) return;
            float dt = Time.deltaTime;
            phase += dt * 4f;
            art.Visual.localScale = new Vector3(Mathf.Max(0.25f, Mathf.Abs(Mathf.Cos(phase))), 1f, 1f);

            // ímã
            var gm = GameManager.I;
            var p = gm != null ? gm.Player : null;
            if (p != null && !p.Dead && p.ControlsEnabled && p.Powers.Active(PowerType.Magnet))
            {
                Vector3 d = p.transform.position - transform.position;
                float dist = d.magnitude;
                if (dist < Upgrades.MagnetRadius)
                {
                    transform.position += d / Mathf.Max(dist, 0.01f) * (14f * dt);
                    if (dist < 0.5f) OnPlayerTouch(p);
                }
            }
        }

        public override void OnPlayerTouch(PlayerController p)
        {
            if (taken) return;
            taken = true;
            GameManager.I.AddCoin(transform.position);
            Destroy(gameObject);
        }
    }
}
