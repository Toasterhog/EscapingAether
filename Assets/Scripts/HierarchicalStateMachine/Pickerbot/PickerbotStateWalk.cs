using EnemyStates;
using UnityEngine;

namespace PickerbotStates
{
    public class PickerbotStateWalk :  PickerbotState
    {
        private float enterTime;
        private float direction;
        [SerializeField] private float speed = 3f;
        [SerializeField] private Vector2 stateDurationRange = new Vector2(0.1f, 3f);
        private float stateDuration;
        [SerializeField] private Collider2D wallDetector;
        [SerializeField] private LayerMask wallDetectLayer;
        private float wallDetectorOffsetXAbsolute = 1f;
        [SerializeField] private Sprite walkSprite;

        protected override void OnProcess()
        {
            ctx.Velocity.x = direction * speed;
            if (enterTime + stateDuration < Time.time)
            {
                ChangeState(idleState);
                return;
            }

            if (wallDetector.IsTouchingLayers(wallDetectLayer))
            {
                SetDirectin(-direction);
            }
        }

        protected override void OnEnter()
        {
            enterTime = Time.time;
            stateDuration = Random.Range(stateDurationRange.x, stateDurationRange.y);
            ctx.spriteRenderer.color = Color.blueViolet;
            ctx.spriteRenderer.sprite = walkSprite;
            SetDirectin(ctx.spriteRenderer.flipX ? -1 : 1);
        }

        void start()
        {
            wallDetectorOffsetXAbsolute = wallDetector.offset.x;
        }

        private void SetDirectin(float dir)
        {
            direction = dir;
            ctx.FaceDirection =  dir;
            wallDetector.offset = new Vector2(wallDetectorOffsetXAbsolute * dir, 0);
        }
    }
}