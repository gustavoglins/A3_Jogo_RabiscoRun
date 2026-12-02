using UnityEngine;

namespace SketchRunner
{
    public sealed class Enemy : WorldItem
    {
        public enum Kind { Walker, Flyer }

        Kind kind;
        Vector3 origin;
        float range, speed, phase, halfH;
        float dir = 1f;
        bool dead;
        SketchRenderer art;

        public static Enemy Create(Transform parent, Kind kind, Vector3 pos, float range)
        {
            var go = new GameObject(kind == Kind.Walker ? "Walker" : "Flyer");
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            MakeKinematic(go);
            var bc = go.AddComponent<BoxCollider2D>();
            bc.isTrigger = true;
            bc.size = kind == Kind.Walker ? new Vector2(0.8f, 0.8f) : new Vector2(0.9f, 0.6f);
            var e = go.AddComponent<Enemy>();
            e.kind = kind;
            e.origin = pos;
            e.range = range;
            e.halfH = bc.size.y * 0.5f;
            e.speed = kind == Kind.Walker ? Random.Range(1.4f, 2.2f) : Random.Range(1.2f, 1.8f);
            e.phase = Random.value * 6.28f;
            e.art = SketchRenderer.Attach(go, kind == Kind.Walker ? SketchArt.WalkerArt : SketchArt.FlyerArt, bc.size, 6, true);
            return e;
        }

        void Update()
        {
            if (dead) return;
            float dt = Time.deltaTime;
            Vector3 p = transform.position;
            if (kind == Kind.Walker)
            {
                p.x += dir * speed * dt;
                if (p.x > origin.x + range) { p.x = origin.x + range; dir = -1f; }
                else if (p.x < origin.x - range) { p.x = origin.x - range; dir = 1f; }
                art.Visual.localScale = new Vector3(dir, 1f, 1f);
            }
            else
            {
                phase += dt * speed;
                p.x = origin.x + Mathf.Sin(phase) * range;
                p.y = origin.y + Mathf.Sin(phase * 2f) * 0.5f;
            }
            transform.position = p;
        }

        public override void OnPlayerTouch(PlayerController p)
        {
            if (dead) return;
            if (p.IsDashing)
            {
                Kill(p, false);
                return;
            }
            // pisou em cima? (pés acima do centro do inimigo e caindo)
            bool above = p.FeetY > transform.position.y + halfH * 0.2f && p.Velocity.y <= 1.5f;
            if (above) Kill(p, true);
            else p.TakeHit();
        }

        void Kill(PlayerController p, bool bounce)
        {
            dead = true;
            GameManager.I.AddKill(transform.position);
            if (bounce) p.Bounce();
            Sfx.Stomp();
            Destroy(gameObject);
        }
    }
}
