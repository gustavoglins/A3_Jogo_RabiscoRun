using UnityEngine;

namespace SketchRunner
{
    /// Uma borracha gigante que persegue o jogador apagando o mundo atrás dela.
    /// Encostou na frente dela = fim de jogo. Desligue em GameConfig.EraserEnabled.
    public sealed class Eraser : MonoBehaviour
    {
        const float BodyWidth = 3.2f;
        const float Height = 46f;

        public float Front { get; private set; } // x da borda direita (a que apaga)
        public bool Running = true;

        float speed = GameConfig.EraserStartSpeed;
        Transform body, wipe;

        public static Eraser Create(Transform parent, float front)
        {
            var go = new GameObject("Eraser");
            go.transform.SetParent(parent, false);
            var e = go.AddComponent<Eraser>();
            e.Front = front;

            var b = new GameObject("Body");
            b.transform.SetParent(go.transform, false);
            e.body = b.transform;
            SketchRenderer.Attach(b, SketchArt.EraserArt, new Vector2(BodyWidth, Height), 51, false);

            if (!GameConfig.CollisionBoxesOnly)
            {
                // "papel apagado": cobre tudo que fica atrás da borracha
                var w = new GameObject("Wipe");
                w.transform.SetParent(go.transform, false);
                e.wipe = w.transform;
                var sr = w.AddComponent<SpriteRenderer>();
                sr.sprite = SketchArt.Box;
                sr.color = GameConfig.PaperColor;
                sr.sortingOrder = 50;
                w.transform.localScale = new Vector3(120f, Height, 1f);
            }

            e.Place();
            return e;
        }

        void Place()
        {
            body.position = new Vector3(Front - BodyWidth * 0.5f, 3f, 0f);
            if (wipe != null) wipe.position = new Vector3(Front - BodyWidth - 60f, 3f, 0f);
        }

        void Update()
        {
            if (!Running) return;
            float dt = Time.deltaTime;
            speed = Mathf.Min(GameConfig.EraserMaxSpeed, speed + GameConfig.EraserAcceleration * dt);
            Front += speed * dt;

            var gm = GameManager.I;
            if (gm != null && gm.Player != null)
                Front = Mathf.Max(Front, gm.Player.transform.position.x - GameConfig.EraserMaxGap);

            Place();
        }
    }
}
