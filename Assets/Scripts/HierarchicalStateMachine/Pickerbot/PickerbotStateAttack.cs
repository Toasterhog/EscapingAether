using EnemyStates;
using UnityEngine;

namespace PickerbotStates
{
    public class PickerbotStateAttack :  PickerbotState
    {
        private float enterTime;
        public float stateDuration = 1f;
        public Sprite SpriteAttack;
        private bool haveAttacked; //temp
        
        protected override void OnProcess()
        {
            if(enterTime + stateDuration*0.5f < Time.time && !haveAttacked)
            {
                ctx.attackScript.SetHitPosX(ctx.FaceDirection);
                ctx.attackScript.Attack();
                haveAttacked = true;
            }
            else if(enterTime + stateDuration < Time.time) ChangeState(chaseState);
        }
        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.red;
            enterTime = Time.time;
            ctx.spriteRenderer.sprite = SpriteAttack;
            // ctx.attackScript.SetHitPosX(ctx.FaceDirection);
            //ctx.attackScript.Attack();
            ctx.Velocity = Vector2.zero;
            haveAttacked = false;
        }
    }
}