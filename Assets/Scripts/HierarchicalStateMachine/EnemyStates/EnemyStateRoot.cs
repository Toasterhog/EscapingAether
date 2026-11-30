using UnityEngine;

namespace EnemyStates
{
    public class EnemyStateRoot : EnemyState
    {
        public EnemyStateGrounded grounded;
        //public Airborne airborne;
        
        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.gray;
        }

        public override State GetInitialState() => grounded;
        public override State[] GetCildStates()
        {
            return new State[] {grounded};
        }
    }
}

