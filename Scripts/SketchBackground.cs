using UnityEngine;

namespace SketchRunner
{
    /// Fundo de caderno: linhas de papel pautado fixas na tela + rabiscos que passam devagar (parallax).
    public sealed class SketchBackground : MonoBehaviour
    {
        const float DoodleTile = 16f;

        Camera cam;
        SpriteRenderer lines, doodles;
        float lastAspect = -1f;

        public static SketchBackground Create(Camera cam)
        {
            var go = new GameObject("Background");
            var bg = go.AddComponent<SketchBackground>();
            bg.cam = cam;
            bg.lines = bg.Layer("Lines", SketchArt.LinesTile, -100);
            bg.doodles = bg.Layer("Doodles", SketchArt.DoodleTile, -90);
            if (GameConfig.CollisionBoxesOnly)
            {
                bg.lines.enabled = false;
                bg.doodles.enabled = false;
            }
            return bg;
        }

        SpriteRenderer Layer(string layerName, Sprite sprite, int order)
        {
            var g = new GameObject(layerName);
            g.transform.SetParent(transform, false);
            var sr = g.AddComponent<SpriteRenderer>();
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }

        void LateUpdate()
        {
            if (cam == null) return;
            float h = cam.orthographicSize * 2f;
            float w = h * cam.aspect;
            Vector3 c = cam.transform.position;

            if (!Mathf.Approximately(cam.aspect, lastAspect))
            {
                lastAspect = cam.aspect;
                lines.size = new Vector2(w + 2f, h + 2f);
                doodles.size = new Vector2(w + 2f * DoodleTile + 2f, h + 2f * DoodleTile + 2f);
            }

            // linhas: ficam paradas em relação à tela (a "página")
            lines.transform.position = new Vector3(c.x, c.y, 0f);

            // rabiscos: andam mais devagar que a câmera; o deslocamento se repete a cada tile, então emenda sem salto
            doodles.transform.position = new Vector3(
                c.x - Mathf.Repeat(c.x * 0.35f, DoodleTile),
                c.y - Mathf.Repeat(c.y * 0.25f, DoodleTile),
                0f);
        }
    }
}
