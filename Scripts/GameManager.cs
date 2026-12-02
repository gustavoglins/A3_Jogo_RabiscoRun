using UnityEngine;

namespace SketchRunner
{
    public enum GameState { Menu, Playing, Paused, GameOver, Shop }

    /// Controla o estado do jogo, a pontuação e o ciclo de cada partida.
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager I;

        public GameState State = GameState.Menu;
        public PlayerController Player;
        public CameraFollow Cam;
        public Eraser Chaser;
        public LevelGenerator Level;
        public GameUI UI;

        // ---- estatísticas da partida ----
        public float Meters;
        public int CoinsCollected, Kills, CoinPoints, KillPoints;
        float distScore, maxX;

        public int DistancePoints { get { return Mathf.FloorToInt(distScore); } }
        public int TotalScore { get { return DistancePoints + CoinPoints + KillPoints; } }
        public float ScoreMult { get { return (Player != null && Player.Powers.Active(PowerType.Star)) ? 2f : 1f; } }

        // ---- resultado ----
        public int CoinsEarned, PrevBest;
        public bool NewRecord;

        float gameOverTime;
        GameState shopReturn = GameState.Menu;
        Transform worldRoot;

        void Awake()
        {
            I = this;
        }

        void OnDestroy()
        {
            if (I == this) I = null;
            Time.timeScale = 1f;
        }

        /// Chamado uma vez pelo Bootstrap.
        public void Setup(Camera camera)
        {
            Cam = camera.GetComponent<CameraFollow>();
            if (Cam == null) Cam = camera.gameObject.AddComponent<CameraFollow>();
            Cam.Init(camera);
            SketchBackground.Create(camera);
            BuildWorld(true);
            State = GameState.Menu;
        }

        /// preview = true: mundo parado atrás do menu (jogador sem controle, sem borracha).
        void BuildWorld(bool preview)
        {
            if (worldRoot != null) Destroy(worldRoot.gameObject);
            worldRoot = new GameObject("World").transform;
            Chaser = null;

            Player = PlayerController.Create(worldRoot, new Vector3(0f, 0.75f, 0f));
            Player.ControlsEnabled = !preview;

            var lg = new GameObject("Level");
            lg.transform.SetParent(worldRoot, false);
            Level = lg.AddComponent<LevelGenerator>();
            Level.Begin(worldRoot);

            if (!preview)
            {
                Player.Powers.Shields = Mathf.Min(PowerState.MaxShields, Upgrades.StartShields);
                if (GameConfig.EraserEnabled) Chaser = Eraser.Create(worldRoot, -GameConfig.EraserStartGap);
            }

            Cam.Snap(Player.transform.position);
            Cam.Target = Player.transform;
        }

        public void StartRun()
        {
            Time.timeScale = 1f;
            Meters = 0f;
            CoinsCollected = 0;
            Kills = 0;
            CoinPoints = 0;
            KillPoints = 0;
            distScore = 0f;
            maxX = 0f;
            CoinsEarned = 0;
            NewRecord = false;
            BuildWorld(false);
            State = GameState.Playing;
        }

        void Update()
        {
            if ((Application.isEditor || Debug.isDebugBuild) && GameInput.DebugCoinsPressed)
            {
                SaveData.Coins += 500;
                SaveData.Save();
            }

            switch (State)
            {
                case GameState.Menu:
                    if (GameInput.ConfirmPressed) { Sfx.Click(); StartRun(); }
                    else if (GameInput.ShopPressed) OpenShop(GameState.Menu);
                    break;

                case GameState.Playing:
                    UpdatePlaying();
                    break;

                case GameState.Paused:
                    if (GameInput.PausePressed) Resume();
                    break;

                case GameState.GameOver:
                    // pequena espera para não reiniciar sem querer (quem estava apertando pulo)
                    if (Time.unscaledTime - gameOverTime > 0.9f)
                    {
                        if (GameInput.ConfirmPressed || GameInput.RestartPressed) { Sfx.Click(); StartRun(); }
                        else if (GameInput.ShopPressed) OpenShop(GameState.GameOver);
                        else if (GameInput.PausePressed) GoMenu();
                    }
                    break;

                case GameState.Shop:
                    if (GameInput.PausePressed) CloseShop();
                    break;
            }
        }

        void UpdatePlaying()
        {
            if (GameInput.PausePressed)
            {
                Pause();
                return;
            }

            var p = Player;
            if (p == null || p.Dead) return;

            // distância: só conta avanço para a direita
            float x = p.transform.position.x;
            if (x > maxX)
            {
                distScore += (x - maxX) * ScoreMult;
                maxX = x;
            }
            Meters = maxX;

            // formas de morrer
            if (p.transform.position.y < Cam.KillY) p.Die();
            else if (Chaser != null && x - 0.3f < Chaser.Front) p.Die();
        }

        // ------------------------------------------------------------------
        public void AddCoin(Vector3 pos)
        {
            if (State != GameState.Playing) return;
            CoinsCollected++;
            int pts = Mathf.RoundToInt(10f * ScoreMult * Upgrades.CoinValueMult);
            CoinPoints += pts;
            Sfx.Coin();
            Popup("+" + pts, pos + Vector3.up * 0.5f, new Color(0.80f, 0.55f, 0.05f));
        }

        public void AddKill(Vector3 pos)
        {
            if (State != GameState.Playing) return;
            Kills++;
            int pts = Mathf.RoundToInt(50f * ScoreMult);
            KillPoints += pts;
            Popup("+" + pts, pos + Vector3.up * 0.6f, new Color(0.78f, 0.22f, 0.45f));
        }

        public void Popup(string text, Vector3 worldPos, Color color)
        {
            if (UI != null) UI.AddPopup(text, worldPos, color);
        }

        /// O PlayerController avisa aqui quando morre: fecha a partida, soma moedas e confere o recorde.
        public void OnPlayerDied()
        {
            if (State != GameState.Playing) return;
            State = GameState.GameOver;
            gameOverTime = Time.unscaledTime;
            if (Chaser != null) Chaser.Running = false;
            Cam.Target = null;
            Cam.Shake(0.4f);

            CoinsEarned = Mathf.RoundToInt(CoinsCollected * Upgrades.CoinValueMult);
            SaveData.Coins += CoinsEarned;
            PrevBest = SaveData.Best;
            int score = TotalScore;
            NewRecord = score > PrevBest;
            if (NewRecord) SaveData.Best = score;
            SaveData.Save();
        }

        // ------------------------------------------------------------------
        void Pause()
        {
            State = GameState.Paused;
            Time.timeScale = 0f;
        }

        public void Resume()
        {
            Time.timeScale = 1f;
            State = GameState.Playing;
        }

        public void OpenShop(GameState from)
        {
            shopReturn = from;
            State = GameState.Shop;
            Sfx.Click();
        }

        public void CloseShop()
        {
            State = shopReturn;
            Sfx.Click();
        }

        public void GoMenu()
        {
            Time.timeScale = 1f;
            BuildWorld(true);
            State = GameState.Menu;
        }
    }
}
