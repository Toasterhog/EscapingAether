using UnityEngine;

namespace EnemyStates
{
    public class EnemyStateGrounded : EnemyState
    {
        public EnemyState idle;
        public EnemyState walk;
        public EnemyState fall;
        public float moveSpeed = 7f;
        public float moveAcceleration = 50f;
        public float moveTurnAroundAccleration = 90f;
        public float moveFriction = 40f;
        protected override void OnProcess()
        {
            
            if (!ctx.Grounded) //måste vara i denna ordning och med else if, jättekonstig bugg annars
            {
                ChangeState(fall);
            }
        }
        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.gray;
        }

        public override State GetInitialState() => idle;
        public override State[] GetCildStates()
        {
            return new State[] {idle};
        }
    }
}

