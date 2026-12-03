using UnityEngine;

namespace EnemyStates
{
    public class GoombaStateWalk : EnemyState
    {
        public Collider2D wallDetectCollider;
        public LayerMask wallDetectLayer;
        public GameObject spinnyBlades;
        public float moveSpeed = 7f;
        public float moveAcceleration = 50f;
        public float moveTurnAroundAccleration = 90f;
        public float moveFriction = 40f;
        public float animSpeedMultiplier = 2f;
        public AudioSource BladeSpinnAudioSource;

        private int direction = 1;
        //private float bladeRotation;
        protected override void OnProcess()
        {
            if (wallDetectCollider.IsTouchingLayers(wallDetectLayer))
            {
                direction = -direction;
                ctx.spriteRenderer.flipX = direction < 0;
                wallDetectCollider.offset = new Vector2(0.5f * direction, wallDetectCollider.offset.y);
            }
            ctx.ApplyMoeveX(direction * moveSpeed, moveAcceleration, moveTurnAroundAccleration, moveFriction);
            ctx.animator.speed = Mathf.Max(0,ctx.Velocity.x * animSpeedMultiplier/ moveSpeed * direction);
            float bladeRotationDelta = ctx.Velocity.x * animSpeedMultiplier;
            spinnyBlades.transform.Rotate(Vector3.forward, -bladeRotationDelta);

        }
        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.white;
        }

        public override State GetInitialState() => null;
        public override State[] GetCildStates()
        {
            return new State[] {};
        }

        public float VelocityToVolume(float vel)
        {
            return Mathf.Clamp(Mathf.Abs(vel)*0.6f, 0, 1f);
        }
    }
}

