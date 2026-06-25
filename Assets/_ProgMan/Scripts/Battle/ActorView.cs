using ProgMan.Core;
using UnityEngine;

namespace ProgMan.Battle
{
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(AnimationStateController))]
    public sealed class ActorView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private AnimationStateController animationStateController;
        [SerializeField] private Transform damageAnchor;
        [SerializeField] private Color fallbackColor = Color.white;
        [SerializeField] private Vector2 fallbackSpriteSize = Vector2.one;

        public Transform DamageAnchor
        {
            get { return damageAnchor != null ? damageAnchor : transform; }
        }

        public AnimationStateController Animation
        {
            get { return animationStateController; }
        }

        private void Awake()
        {
            EnsureReferences();
            EnsureFallbackSprite();
        }

        public void Configure(BattleActor actor, Color tint, bool facingRight)
        {
            EnsureReferences();
            EnsureFallbackSprite();
            fallbackColor = tint;

            if (spriteRenderer != null)
            {
                spriteRenderer.color = tint;
            }

            if (animationStateController != null)
            {
                animationStateController.SetBaseColor(tint);
                animationStateController.SetState(ActorAnimationState.Idle, facingRight);
            }

            gameObject.name = actor != null && !string.IsNullOrEmpty(actor.Name)
                ? actor.Name
                : gameObject.name;
        }

        public void PlayIdle(bool facingRight)
        {
            animationStateController.SetState(ActorAnimationState.Idle, facingRight);
        }

        public void PlayAttack(bool facingRight)
        {
            animationStateController.SetState(ActorAnimationState.Attack, facingRight);
        }

        public void PlayHit(bool facingRight)
        {
            animationStateController.SetState(ActorAnimationState.Hit, facingRight);
        }

        public void PlayDead(bool facingRight)
        {
            animationStateController.SetState(ActorAnimationState.Dead, facingRight);
        }

        private void EnsureReferences()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            if (animationStateController == null)
            {
                animationStateController = GetComponent<AnimationStateController>();
            }

            if (damageAnchor == null)
            {
                Transform existingAnchor = transform.Find("DamageAnchor");
                if (existingAnchor != null)
                {
                    damageAnchor = existingAnchor;
                }
                else
                {
                    GameObject anchor = new GameObject("DamageAnchor");
                    anchor.transform.SetParent(transform, false);
                    anchor.transform.localPosition = new Vector3(0f, fallbackSpriteSize.y * 0.65f, 0f);
                    damageAnchor = anchor.transform;
                }
            }
        }

        private void EnsureFallbackSprite()
        {
            if (spriteRenderer == null || spriteRenderer.sprite != null)
            {
                return;
            }

            Texture2D texture = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            for (int y = 0; y < texture.height; y += 1)
            {
                for (int x = 0; x < texture.width; x += 1)
                {
                    texture.SetPixel(x, y, Color.white);
                }
            }

            texture.Apply();
            texture.name = gameObject.name + "_FallbackSprite";
            spriteRenderer.sprite = Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                16f);
            transform.localScale = new Vector3(fallbackSpriteSize.x, fallbackSpriteSize.y, 1f);
            spriteRenderer.color = fallbackColor;
        }
    }
}
