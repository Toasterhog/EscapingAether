using EnemyStates;
using UnityEngine;

namespace PickerbotStates
{
    public class PickerbotStateDie :  PickerbotState
    {
        public float StateDuration = 0.5f;
        private float entertime;

        protected override void OnProcess()
        {
            if(entertime + StateDuration < Time.time) ChangeState(chaseState);
        }

        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.brown;
            entertime = Time.time;
        }
    }
}