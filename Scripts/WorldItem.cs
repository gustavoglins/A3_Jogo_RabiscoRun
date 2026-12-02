using UnityEngine;

namespace SketchRunner
{
    public abstract class WorldItem : MonoBehaviour
    {
        public abstract void OnPlayerTouch(PlayerController p);

        protected static void MakeKinematic(GameObject go)
        {
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }
}
