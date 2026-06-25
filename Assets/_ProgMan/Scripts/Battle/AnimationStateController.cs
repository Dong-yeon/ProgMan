using UnityEngine;

namespace ProgMan.Battle
{
    public enum ActorAnimationState
    {
        Idle,
        Attack,
        Skill,
        Hit,
        Dead
    }

    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class AnimationStateController : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private float idleBobHeight = 0.045f;
        [SerializeField] private float idleBobSpeed = 3.2f;
        [SerializeField] private float actionDuration = 0.22f;

        private ActorAnimationState currentState = ActorAnimationState.Idle;
        private Color baseColor = Color.white;
        private Vector3 baseLocalPosition;
        private Vector3 baseLocalScale = Vector3.one;
        private float stateTime;
        private bool facingRight = true;

        private void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            if (visualRoot == null)
            {
                visualRoot = transform;
            }

            baseLocalPosition = visualRoot.localPosition;
            baseLocalScale = visualRoot.localScale;
            baseColor = spriteRenderer != null ? spriteRenderer.color : Color.white;
        }

        public void SetBaseColor(Color color)
        {
            baseColor = color;
            if (spriteRenderer != null)
            {
                spriteRenderer.color = color;
            }
        }

        public void SetState(ActorAnimationState state, bool faceRight)
        {
            currentState = state;
            facingRight = faceRight;
            stateTime = 0f;
        }

        private void Update()
        {
            stateTime += Time.deltaTime;

            if (visualRoot == null)
            {
                return;
            }

            float direction = facingRight ? 1f : -1f;
            Vector3 nextPosition = baseLocalPosition;
            Vector3 nextScale = new Vector3(
                Mathf.Abs(baseLocalScale.x) * direction,
                baseLocalScale.y,
                baseLocalScale.z);
            Color nextColor = baseColor;

            if (currentState == ActorAnimationState.Idle)
            {
                nextPosition.y += Mathf.Sin(Time.time * idleBobSpeed) * idleBobHeight;
            }
            else if (currentState == ActorAnimationState.Attack || currentState == ActorAnimationState.Skill)
            {
                float t = Mathf.Clamp01(stateTime / actionDuration);
                float lunge = Mathf.Sin(t * Mathf.PI);
                nextPosition.x += direction * 0.18f * lunge;
                nextScale.y *= 1f - 0.06f * lunge;
                nextScale.x *= 1f + 0.08f * lunge;

                if (t >= 1f)
                {
                    currentState = ActorAnimationState.Idle;
                    stateTime = 0f;
                }
            }
            else if (currentState == ActorAnimationState.Hit)
            {
                float t = Mathf.Clamp01(stateTime / actionDuration);
                float pulse = Mathf.Sin(t * Mathf.PI);
                nextColor = Color.Lerp(baseColor, Color.white, pulse);
                nextPosition.x -= direction * 0.08f * pulse;

                if (t >= 1f)
                {
                    currentState = ActorAnimationState.Idle;
                    stateTime = 0f;
                }
            }
            else if (currentState == ActorAnimationState.Dead)
            {
                nextPosition.y -= 0.12f;
                nextScale.y *= 0.45f;
                nextScale.x *= 1.12f;
                nextColor = new Color(baseColor.r, baseColor.g, baseColor.b, 0.45f);
            }

            visualRoot.localPosition = nextPosition;
            visualRoot.localScale = nextScale;

            if (spriteRenderer != null)
            {
                spriteRenderer.color = nextColor;
            }
        }
    }
}
