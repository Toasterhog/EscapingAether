using UnityEngine;
using UnityEngine.Serialization;

namespace PickerbotStates
{
    public class PickerbotStateIdle :  PickerbotState
    {
        [FormerlySerializedAs("spriteDurationRandomRange")] [SerializeField] private Vector2 flipTimeRandomRange;
        private float flipTime;

        [SerializeField] private Vector2 stateDurationRange = Vector2.one;
        private float stateDuration;
        private float enterStateTime;

        protected override void OnProcess()
        {
            if (enterStateTime + stateDuration <= Time.time)
            {
                ChangeState(walkState);
            }
            else if (flipTime <= Time.time)
            {
                flipTime = Time.time + Random.Range(flipTimeRandomRange.x,flipTimeRandomRange.y);
                ctx.FaceDirection = -ctx.FaceDirection;
            }
            ctx.ApplyWalkSpeed(0);
        }

        protected override void OnEnter()
        {
            enterStateTime = Time.time;
            stateDuration = Random.Range(stateDurationRange.x, stateDurationRange.y);
            flipTime = Time.time + Random.Range(flipTimeRandomRange.x,flipTimeRandomRange.y);
            ctx.PickAnimator.Play("Idle");
        }
    }
}