using UnityEngine;

namespace PlayerStates
{
    public class Climb : PlayerState
    {
        [SerializeField] private float ClimbSpeed = 5f;
        [SerializeField] private float GravityScale = 0f;
        [SerializeField] private string ladderLayer = "Ladder";

        public bool IntersectsLadder()
        {
            Debug.Log("int ladd func");
            return ctx.bodyCheckCollider.IsTouchingLayers(LayerMask.NameToLayer(ladderLayer));
        }
        protected override void OnProcess()
        {
            if (!IntersectsLadder())
            {
                Parent.ChangeState(((Airborne)Parent).jump);
            }
            else if (!ctx.JumpInput)
            {
                Parent.ChangeState(((Airborne)Parent).upwardsFall);
            }
        }

        protected override void OnEnter()
        {
            Debug.Log("enter ladder");
            ctx.body.gravityScale = GravityScale;
            ctx.Velocity.y = ClimbSpeed;
            ctx.spriteRenderer.color = Color.pink;
            
        }

        public override State[] GetCildStates() => new State[] {};
    }

}
