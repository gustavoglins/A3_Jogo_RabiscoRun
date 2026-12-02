using UnityEngine;

namespace SketchRunner
{
    public sealed class PowerPickup : WorldItem
    {
        PowerType type;
        bool taken;
        float phase;
        SketchRenderer art;

        public static PowerPickup Create(Transform parent, Vector3 pos, PowerType type)
        {
            var go = new GameObject("Power_" + type);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            MakeKinematic(go);
            var cc = go.AddComponent<CircleCollider2D>();
            cc.radius = 0.5f;
            cc.isTrigger = true;
            var pp = go.AddComponent<PowerPickup>();
            pp.type = type;
            pp.art = SketchRenderer.Attach(go, SketchArt.IconArt[(int)type], new Vector2(0.8f, 0.8f), 6, true);
            pp.phase = Random.value * 6.28f;
            return pp;
        }

        void Update()
        {
            if (taken) return;
            phase += Time.deltaTime * 3f;
            art.Visual.localPosition = new Vector3(0f, Mathf.Sin(phase) * 0.12f, 0f);
            float s = 1f + Mathf.Sin(phase * 2f) * 0.06f;
            art.Visual.localScale = new Vector3(s, s, 1f);
        }

        public override void OnPlayerTouch(PlayerController p)
        {
            if (taken) return;
            taken = true;
            p.Powers.Give(type);
            Sfx.Power();
            GameManager.I.Popup(PowerInfo.Names[(int)type] + "!", transform.position + Vector3.up * 0.8f, PowerInfo.Colors[(int)type]);
            Destroy(gameObject);
        }
    }
}
