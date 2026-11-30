using UnityEngine;

namespace EnemyStates
{
    public class GoombaStateWalk : EnemyState
    {
        public Collider2D wallDetectCollider;
        public LayerMask XBounceDetectLayer;
        public float moveSpeed = 7f;
        public float moveAcceleration = 50f;
        public float moveTurnAroundAccleration = 90f;
        public float moveFriction = 40f;

        private int direction = 1;
        protected override void OnProcess()
        {
            if (wallDetectCollider.IsTouchingLayers(XBounceDetectLayer))
            {
                direction = -direction;
                ctx.LookingRight = direction > 0;
                wallDetectCollider.offset = new Vector2(0.5f * direction, wallDetectCollider.offset.y);
            }
            ctx.ApplyMoeveX(direction * moveSpeed, moveAcceleration, moveTurnAroundAccleration, moveFriction);
            
        }
        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.blue;
        }

        public override State GetInitialState() => null;
        public override State[] GetCildStates()
        {
            return new State[] {};
        }
    }
}

