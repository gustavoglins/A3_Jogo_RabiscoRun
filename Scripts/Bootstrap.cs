using UnityEngine;

namespace SketchRunner
{
    /// Monta o jogo inteiro sozinho ao apertar Play, em qualquer cena (inclusive a SampleScene vazia).
    /// Nada para arrastar na Hierarquia.
    public static class Bootstrap
    {
        // Limpa estáticos caso o "Domain Reload" esteja desligado nas opções de Play Mode.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            GameManager.I = null;
            SketchArt.Reset();
            Sfx.Reset();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init()
        {
            if (GameManager.I != null) return;

            Camera cam = Camera.main;
            if (cam == null) cam = UnityEngine.Object.FindFirstObjectByType<Camera>();
            if (cam == null)
            {
                var cg = new GameObject("Main Camera");
                cg.tag = "MainCamera";
                cam = cg.AddComponent<Camera>();
            }

            cam.orthographic = true;
            cam.orthographicSize = GameConfig.CameraSize;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = GameConfig.PaperColor;
            cam.transform.rotation = Quaternion.identity;
            cam.transform.position = new Vector3(0f, 2f, -10f);

            if (cam.GetComponent<AudioListener>() == null && UnityEngine.Object.FindFirstObjectByType<AudioListener>() == null)
                cam.gameObject.AddComponent<AudioListener>();

            SketchArt.Init();

            var root = new GameObject("SketchRunner");
            var gm = root.AddComponent<GameManager>();   // Awake define GameManager.I
            gm.UI = root.AddComponent<GameUI>();
            Sfx.Init(root);
            gm.Setup(cam);
        }
    }
}
