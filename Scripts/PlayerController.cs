using UnityEngine;

namespace SketchRunner
{
    /// Movimento do personagem: A/D andar, W/Espaço pular, Shift dash.
    /// Usa gravidade própria (gravityScale = 0) para o pulo ser igual em qualquer projeto.
    public sealed class PlayerController : MonoBehaviour
    {
        const float HalfW = 0.35f, HalfH = 0.575f;

        public readonly PowerState Powers = new PowerState();
        public bool ControlsEnabled = true;
        public bool Dead { get; private set; }

        public bool IsDashing { get { return dashTimer > 0f; } }
        public bool IsInvulnerable { get { return invulTimer > 0f || dashTimer > 0f; } }
        public Vector2 Velocity { get { return rb.linearVelocity; } }
        public float FeetY { get { return transform.position.y - HalfH; } }

        /// 0..1: quanto da recarga do dash já passou (1 = pronto).
        public float DashReady
        {
            get { return dashCooldownMax <= 0f ? 1f : 1f - Mathf.Clamp01(dashCooldown / dashCooldownMax); }
        }

        Rigidbody2D rb;
        CapsuleCollider2D col;
        SketchRenderer art;
        SpriteRenderer shield;
        ContactFilter2D filter;
        readonly Collider2D[] buf = new Collider2D[8];

        float moveInput, jumpBuffer, coyote;
        float dashTimer, dashCooldown, dashCooldownMax = 1f, dashDir;
        float invulTimer, animTimer;
        float facing = 1f;
        bool jumpHeld, dashRequested, grounded, wasGrounded, cutAllowed = true;
        int airJumps;
        Vector2 stretch = Vector2.one;

        public static PlayerController Create(Transform parent, Vector3 pos)
        {
            var go = new GameObject("Player");
            go.transform.SetParent(parent, false);
            go.transform.position = pos;

            var body = go.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.sleepMode = RigidbodySleepMode2D.NeverSleep;

            var cap = go.AddComponent<CapsuleCollider2D>();
            cap.size = new Vector2(HalfW * 2f, HalfH * 2f);
            cap.direction = CapsuleDirection2D.Vertical;
            var mat = new PhysicsMaterial2D("PlayerNoFriction");
            mat.friction = 0f;
            mat.bounciness = 0f;
            cap.sharedMaterial = mat;

            return go.AddComponent<PlayerController>();
        }

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            col = GetComponent<CapsuleCollider2D>();
            filter = new ContactFilter2D();
            filter.useTriggers = false;

            art = SketchRenderer.Attach(gameObject, SketchArt.PlayerArt[0], new Vector2(HalfW * 2f, HalfH * 2f), 20, true);

            // bolha do escudo
            var sg = new GameObject("Shield");
            sg.transform.SetParent(transform, false);
            shield = sg.AddComponent<SpriteRenderer>();
            shield.sortingOrder = 21;
            if (GameConfig.CollisionBoxesOnly)
            {
                shield.sprite = SketchArt.Box;
                shield.drawMode = SpriteDrawMode.Sliced;
                shield.size = new Vector2(1.4f, 1.8f);
                shield.color = SketchArt.RingArt.BoxColor;
            }
            else
            {
                shield.sprite = SketchArt.RingArt.Frames[0];
            }
            shield.enabled = false;
        }

        // ------------------------------------------------------------------
        void Update()
        {
            float dt = Time.deltaTime;
            Powers.Tick(dt);
            if (invulTimer > 0f) invulTimer -= dt;

            if (Dead || !ControlsEnabled)
            {
                moveInput = 0f;
                jumpHeld = false;
            }
            else
            {
                moveInput = GameInput.Horizontal;
                jumpHeld = GameInput.JumpHeld;
                if (GameInput.JumpPressed) jumpBuffer = GameConfig.JumpBufferTime;
                if (GameInput.DashPressed) dashRequested = true;
                if (moveInput > 0.1f) facing = 1f;
                else if (moveInput < -0.1f) facing = -1f;
            }
            UpdateArt(dt);
        }

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            Vector2 v = rb.linearVelocity;

            if (Dead)
            {
                v.x = 0f;
                v.y = Mathf.Max(v.y - GameConfig.Gravity * dt, -GameConfig.MaxFallSpeed);
                rb.linearVelocity = v;
                return;
            }

            CheckGround(v.y, dt);

            if (!ControlsEnabled) // prévia do menu: fica parado no chão
            {
                v.x = 0f;
                v.y = Mathf.Max(v.y - GameConfig.Gravity * dt, -GameConfig.MaxFallSpeed);
                rb.linearVelocity = v;
                return;
            }

            jumpBuffer -= dt;
            dashCooldown -= dt;

            // ---- dash ----
            if (dashRequested)
            {
                dashRequested = false;
                if (dashCooldown <= 0f && dashTimer <= 0f) StartDash();
            }
            if (dashTimer > 0f)
            {
                dashTimer -= dt;
                if (dashTimer > 0f)
                {
                    rb.linearVelocity = new Vector2(dashDir * GameConfig.DashSpeed, 0f);
                    return;
                }
                v = new Vector2(dashDir * GameConfig.MoveSpeed, 0f); // sai do dash mantendo o embalo
            }

            // ---- horizontal ----
            float target = moveInput * GameConfig.MoveSpeed;
            float accel = grounded ? GameConfig.GroundAccel : GameConfig.AirAccel;
            if (Mathf.Abs(moveInput) < 0.01f) accel *= grounded ? 1.3f : 0.4f;
            v.x = Mathf.MoveTowards(v.x, target, accel * dt);

            // ---- pulo ----
            if (jumpBuffer > 0f)
            {
                if (coyote > 0f)
                {
                    v.y = GameConfig.JumpSpeed;
                    coyote = 0f;
                    jumpBuffer = 0f;
                    cutAllowed = true;
                    stretch = new Vector2(0.75f, 1.3f);
                    Sfx.Jump();
                }
                else if (airJumps > 0 && Powers.Active(PowerType.Wings))
                {
                    airJumps--;
                    v.y = GameConfig.JumpSpeed * 0.92f;
                    jumpBuffer = 0f;
                    cutAllowed = true;
                    stretch = new Vector2(0.75f, 1.3f);
                    Sfx.Jump();
                }
            }

            // ---- gravidade (cai mais rápido do que sobe; soltar o pulo cedo corta a altura) ----
            float g = GameConfig.Gravity;
            if (v.y < 0f)
            {
                g *= GameConfig.FallMultiplier;
                cutAllowed = true;
            }
            else if (v.y > 0f && !jumpHeld && cutAllowed)
            {
                g *= GameConfig.JumpCutMultiplier;
            }
            v.y = Mathf.Max(v.y - g * dt, -GameConfig.MaxFallSpeed);
            rb.linearVelocity = v;
        }

        void CheckGround(float vy, float dt)
        {
            wasGrounded = grounded;
            grounded = false;
            if (vy <= 0.1f)
            {
                Vector2 p = rb.position + new Vector2(0f, -HalfH - 0.05f);
                int n = Physics2D.OverlapBox(p, new Vector2(HalfW * 1.5f, 0.1f), 0f, filter, buf);
                for (int i = 0; i < n; i++)
                {
                    if (buf[i] != col) { grounded = true; break; }
                }
            }

            if (grounded)
            {
                coyote = GameConfig.CoyoteTime;
                airJumps = 1;
                cutAllowed = true;
                if (!wasGrounded) stretch = new Vector2(1.25f, 0.8f);
            }
            else
            {
                coyote -= dt;
            }
        }

        void StartDash()
        {
            dashDir = Mathf.Abs(moveInput) > 0.1f ? Mathf.Sign(moveInput) : facing;
            facing = dashDir;
            dashTimer = GameConfig.DashTime;
            dashCooldownMax = Powers.Active(PowerType.Turbo) ? 0.25f : GameConfig.DashCooldown * Upgrades.DashCooldownMult;
            dashCooldown = dashCooldownMax;
            stretch = new Vector2(1.3f, 0.8f);
            Sfx.Dash();
        }

        // ------------------------------------------------------------------
        void OnTriggerEnter2D(Collider2D other) { Touch(other); }
        void OnTriggerStay2D(Collider2D other) { Touch(other); }

        void Touch(Collider2D other)
        {
            if (Dead || !ControlsEnabled) return;
            var item = other.GetComponent<WorldItem>();
            if (item != null) item.OnPlayerTouch(this);
        }

        // ------------------------------------------------------------------
        /// Leva um golpe: um escudo absorve; sem escudo, morre.
        public void TakeHit()
        {
            if (Dead || IsInvulnerable) return;
            if (Powers.Shields > 0)
            {
                Powers.Shields--;
                invulTimer = 1.3f;
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 9f);
                Sfx.Hit();
                GameManager.I.Cam.Shake(0.25f);
                GameManager.I.Popup("Escudo!", transform.position + Vector3.up, PowerInfo.Colors[(int)PowerType.Shield]);
                return;
            }
            Die();
        }

        public void Die()
        {
            if (Dead) return;
            Dead = true;
            col.enabled = false; // cai para fora do mundo
            rb.linearVelocity = new Vector2(0f, 11f);
            Sfx.Hit();
            GameManager.I.OnPlayerDied();
        }

        /// Quique depois de pisar num inimigo.
        public void Bounce()
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, GameConfig.StompBounce);
            cutAllowed = false;
            airJumps = 1;
            jumpBuffer = 0f;
            stretch = new Vector2(0.8f, 1.25f);
        }

        // ------------------------------------------------------------------
        void UpdateArt(float dt)
        {
            stretch = Vector2.Lerp(stretch, Vector2.one, 1f - Mathf.Exp(-14f * dt));

            int pose;
            if (Dead || !grounded) pose = 3;
            else if (IsDashing) pose = 1;
            else if (Mathf.Abs(rb.linearVelocity.x) > 0.6f && Mathf.Abs(moveInput) > 0.01f)
            {
                animTimer += dt;
                pose = ((int)(animTimer / 0.11f) % 2 == 0) ? 1 : 2;
            }
            else pose = 0;
            if (IsDashing) pose = 1;

            art.SetFrames(SketchArt.PlayerArt[pose].Frames);
            art.Visual.localScale = new Vector3(facing * stretch.x, stretch.y, 1f);

            // pisca enquanto está invulnerável
            bool blink = invulTimer > 0f && ((int)(Time.time * 18f) % 2 == 0);
            art.SetAlpha(blink ? 0.35f : 1f);

            bool hasShield = Powers.Shields > 0 && !Dead;
            if (shield.enabled != hasShield) shield.enabled = hasShield;
        }
    }
}
