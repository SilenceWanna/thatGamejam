using UnityEngine;
using System.Collections.Generic;

namespace MEJA
{
    /// <summary>处理春季角色的移动、跳跃与逐帧人物动作。</summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class SpringPlayerMotor : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer character;
        [SerializeField] private Sprite[] frames;

        private readonly ContactPoint2D[] contacts = new ContactPoint2D[8];
        private Rigidbody2D body;
        private BoxCollider2D feetCollider;
        private int horizontal;
        private float jumpBufferUntil = -1f;
        private float coyoteUntil = -1f;
        private float animationTime;
        private float landingUntil;
        private float launchUntil;
        private int jumpFrame;
        private bool jumping;
        private bool leftGroundSinceJump;
        private bool wasAirborne;
        private bool inputEnabled = true;
        private bool interactionPending;
        private float interactionStarted = -1f;
        private List<LandingPredictor.Surface> landingSurfaces;

        /// <summary>当前运动方向下的预计落点；站稳后清空，碰撞体仍决定实际落点。</summary>
        public LandingPredictor.Prediction? PredictedLanding { get; private set; }

        /// <summary>由关卡创建工具绑定人物图层和按顺序排列的动作帧。</summary>
        public void Configure(SpriteRenderer renderer, Sprite[] animationFrames)
        {
            character = renderer;
            frames = animationFrames;
        }

        /// <summary>取得角色物理组件，物理脚底与人物图像底部共用同一个锚点。</summary>
        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            feetCollider = GetComponent<BoxCollider2D>();
            GameObject terrain = GameObject.Find("站立区域");
            landingSurfaces = LandingPredictor.ReadSurfaces(terrain != null ? terrain.transform : null);
        }

        /// <summary>读取移动和跳跃输入，并按当前运动阶段显示对应动作。</summary>
        private void Update()
        {
            if (!inputEnabled) return;
            IGameInputSource input = GameInput.Current;
            horizontal = Mathf.Clamp(input.MoveAxis, -1, 1);
            if (input.JumpPressed)
                jumpBufferUntil = Time.time + 0.12f;

            if (horizontal != 0) character.flipX = horizontal < 0;
            UpdateAnimation();
        }

        /// <summary>暂停菜单控制角色输入，同时保留垂直速度。</summary>
        public void SetInputEnabled(bool enabled)
        {
            inputEnabled = enabled;
            if (!enabled)
            {
                horizontal = 0;
                jumpBufferUntil = -1f;
                if (body != null) body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
            }
        }

        /// <summary>收集时立即显示掏瓶动作；显现动作在角色落稳后播放。</summary>
        public void PlayInteraction(bool interruptJump)
        {
            if (!interruptJump && (jumping || wasAirborne))
            {
                interactionPending = true;
                return;
            }
            interactionPending = false;
            interactionStarted = Time.time;
            if (frames != null && frames.Length >= 19 && character != null) character.sprite = frames[15];
        }

        /// <summary>按固定物理步长移动；离开边缘后仍保留短暂的起跳宽限。</summary>
        private void FixedUpdate()
        {
            bool grounded = HasGroundContact() && body.linearVelocity.y <= 0.05f;
            if (grounded)
            {
                coyoteUntil = Time.time + 0.1f;
                if (jumping && leftGroundSinceJump) jumping = false;
                if (wasAirborne)
                {
                    jumpFrame = 6;
                    landingUntil = Time.time + 0.3f;
                }
            }
            else
            {
                // 初次启动时物理接触尚未计算，站在地面的角色不应误播落地动作。
                if (jumping || body.linearVelocity.y < -0.05f) wasAirborne = true;
                if (jumping) leftGroundSinceJump = true;
            }
            if (grounded) wasAirborne = false;

            Vector2 velocity = body.linearVelocity;
            velocity.x = horizontal * (SpringLevelLayout.MoveSpeed / SpringLevelLayout.PixelsPerUnit);
            if (jumpBufferUntil >= Time.time && coyoteUntil >= Time.time && !jumping)
            {
                velocity.y = SpringLevelLayout.JumpSpeed / SpringLevelLayout.PixelsPerUnit;
                jumping = true;
                leftGroundSinceJump = false;
                wasAirborne = true;
                jumpFrame = 2;
                launchUntil = Time.time + Time.fixedDeltaTime;
                jumpBufferUntil = -1f;
                coyoteUntil = -1f;
            }
            body.linearVelocity = velocity;

            float minX = SpringLevelLayout.ToWorld(20f, 0f).x;
            float maxX = SpringLevelLayout.ToWorld(1260f, 0f).x;
            if (body.position.x < minX || body.position.x > maxX)
                body.position = new Vector2(Mathf.Clamp(body.position.x, minX, maxX), body.position.y);

            if (jumping || wasAirborne)
            {
                Bounds bounds = feetCollider.bounds;
                PredictedLanding = LandingPredictor.Predict(new Vector2(body.position.x, bounds.min.y),
                    body.linearVelocity, -Physics2D.gravity.y * body.gravityScale, bounds.extents.x,
                    minX, maxX, landingSurfaces);
            }
            else PredictedLanding = null;
        }

        /// <summary>只有来自角色下方的接触才视为可起跳的地面。</summary>
        private bool HasGroundContact()
        {
            int count = feetCollider.GetContacts(contacts);
            for (int i = 0; i < count; i++)
            {
                if (contacts[i].normal.y > 0.6f) return true;
            }
            return false;
        }

        /// <summary>从起跳到落地依次选择七个姿势；落地动作保持 0.3 秒。</summary>
        private void UpdateAnimation()
        {
            if (frames == null || frames.Length < 15 || character == null) return;

            if (interactionPending && !jumping && !wasAirborne) PlayInteraction(false);
            if (interactionStarted >= 0f && Time.time - interactionStarted < 0.4f && frames.Length >= 19)
            {
                int frame = Mathf.Clamp(Mathf.FloorToInt((Time.time - interactionStarted) * 10f), 0, 3);
                character.sprite = frames[15 + frame];
                return;
            }
            interactionStarted = -1f;
            if (jumping || (wasAirborne && jumpFrame != 0))
            {
                if (Time.time < launchUntil) jumpFrame = 2;
                else if (body.linearVelocity.y > 0.72f) jumpFrame = 3;
                else if (body.linearVelocity.y >= -0.36f) jumpFrame = 4;
                else jumpFrame = 5;
                character.sprite = frames[7 + jumpFrame];
                return;
            }
            if (jumpFrame == 6 && Time.time < landingUntil)
            {
                character.sprite = frames[13];
                return;
            }
            if (jumpFrame != 0)
            {
                jumpFrame = 7;
                character.sprite = frames[14];
                if (horizontal == 0) return;
                jumpFrame = 0;
            }

            if (horizontal == 0)
            {
                animationTime = 0f;
                character.sprite = frames[8];
            }
            else
            {
                animationTime += Time.deltaTime;
                character.sprite = frames[Mathf.FloorToInt(animationTime * 10f) % 8];
            }
        }
    }
}
