using UnityEngine;

namespace SketchRunner
{
    /// Efeitos sonoros gerados por código (sem arquivos de áudio).
    public static class Sfx
    {
        static AudioSource src;
        static AudioClip jump, coin, stomp, hit, power, dash, buy, click;

        public static void Reset()
        {
            src = null;
            jump = coin = stomp = hit = power = dash = buy = click = null;
        }

        public static void Init(GameObject host)
        {
            if (src != null) return;
            src = host.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.spatialBlend = 0f;

            jump = Make("jump", 0.16f, t => Sq(280f * t + 0.5f * 1600f * t * t));
            coin = Make("coin", 0.18f, t => Sq((t < 0.06f ? 988f : 1319f) * t));
            stomp = Make("stomp", 0.12f, t => Sn(180f * t - 600f * t * t));
            hit = Make("hit", 0.28f, t => (Random.value * 2f - 1f) * 0.7f + Sn(90f * t) * 0.5f);
            power = Make("power", 0.24f, t => Sq((t < 0.08f ? 523f : (t < 0.16f ? 659f : 784f)) * t));
            dash = Make("dash", 0.16f, t => (Random.value * 2f - 1f) * 0.6f);
            buy = Make("buy", 0.30f, t => Sn(660f * t) * 0.6f + Sn(990f * t) * 0.4f);
            click = Make("click", 0.05f, t => Sq(500f * t));
        }

        /// wave(t) devolve -1..1; o envelope (ataque curto + decaimento) é aplicado aqui.
        static AudioClip Make(string name, float dur, System.Func<float, float> wave)
        {
            const int rate = 44100;
            int n = Mathf.CeilToInt(dur * rate);
            var data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)rate;
                float env = Mathf.Clamp01(1f - t / dur) * Mathf.Min(1f, t * 200f);
                data[i] = wave(t) * env * 0.5f;
            }
            AudioClip clip = AudioClip.Create(name, n, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        // "ciclos" = fase da onda em ciclos (frequência x tempo)
        static float Sq(float cycles) { return Mathf.Sin(cycles * 2f * Mathf.PI) >= 0f ? 1f : -1f; }
        static float Sn(float cycles) { return Mathf.Sin(cycles * 2f * Mathf.PI); }

        static void Play(AudioClip c, float vol)
        {
            if (src != null && c != null) src.PlayOneShot(c, vol);
        }

        public static void Jump() { Play(jump, 0.35f); }
        public static void Coin() { Play(coin, 0.35f); }
        public static void Stomp() { Play(stomp, 0.6f); }
        public static void Hit() { Play(hit, 0.6f); }
        public static void Power() { Play(power, 0.5f); }
        public static void Dash() { Play(dash, 0.4f); }
        public static void Buy() { Play(buy, 0.6f); }
        public static void Click() { Play(click, 0.4f); }
    }
}
