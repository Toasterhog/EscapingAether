using UnityEngine;

namespace EnemyStates
{
    public class GoombaStateWalk : EnemyState
    {
        public Collider2D wallDetectCollider;
        public LayerMask wallDetectLayer;
        public float moveSpeed = 7f;
        public float moveAcceleration = 50f;
        public float moveTurnAroundAccleration = 90f;
        public float moveFriction = 40f;
        public float animSpeedMultiplier = 2f;

        private int direction = 1;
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
    }
}

