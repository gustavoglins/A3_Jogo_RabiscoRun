using UnityEngine;

namespace SketchRunner
{
    /// Câmera que segue o jogador (com um pouco de "olhar à frente") e sabe tremer.
    public sealed class CameraFollow : MonoBehaviour
    {
        const float LookAhead = 3.5f;
        const float MinY = 1f, MaxY = 4f;

        public Transform Target;

        Camera cam;
        Vector3 basePos;
        float shake;

        public Camera Cam { get { return cam; } }
        public float Left { get { return basePos.x - cam.orthographicSize * cam.aspect; } }
        public float Right { get { return basePos.x + cam.orthographicSize * cam.aspect; } }

        /// Abaixo disso o jogador caiu no buraco.
        public float KillY { get { return basePos.y - cam.orthographicSize - 2.5f; } }

        public void Init(Camera c)
        {
            cam = c;
            basePos = new Vector3(0f, 2f, -10f);
            Apply();
        }

        /// Posiciona a câmera direto no alvo, sem suavização.
        public void Snap(Vector3 t)
        {
            basePos = new Vector3(t.x + LookAhead, Mathf.Clamp(t.y + 1.5f, MinY, MaxY), -10f);
            shake = 0f;
            Apply();
        }

        public void Shake(float amount)
        {
            shake = Mathf.Max(shake, amount);
        }

        void LateUpdate()
        {
            if (cam == null) return;
            if (Target != null)
            {
                float dt = Time.deltaTime;
                float tx = Target.position.x + LookAhead;
                float ty = Mathf.Clamp(Target.position.y + 1.5f, MinY, MaxY);
                basePos.x = Mathf.Lerp(basePos.x, tx, 1f - Mathf.Exp(-7f * dt));
                basePos.y = Mathf.Lerp(basePos.y, ty, 1f - Mathf.Exp(-4f * dt));
            }
            shake = Mathf.MoveTowards(shake, 0f, Time.unscaledDeltaTime * 1.5f);
            Apply();
        }

        void Apply()
        {
            Vector2 o = shake > 0.001f ? Random.insideUnitCircle * shake : Vector2.zero;
            transform.position = new Vector3(basePos.x + o.x, basePos.y + o.y, -10f);
        }
    }
}
