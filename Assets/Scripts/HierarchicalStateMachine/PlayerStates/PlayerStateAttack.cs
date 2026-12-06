using UnityEngine;

namespace PlayerStates
{
    public class Attack : PlayerState
    {
        [Tooltip("Multiplicerare med den globala fysik gravitation inställningen. 0 = ingen gravitation, 1 = samma som default, >1 = mer gravitation.")]
        [SerializeField] private float GravityScale = 1f;
        [Tooltip("Tid tills switcha tilbaka till annat state.")]
        [SerializeField] private float duration = 1f;
        private float enterTime;
        
        protected override void OnProcess()
        {
            if (Time.time - enterTime > duration)
            {
                ChangeState(ctx.Root);
            }
        }

        protected override void OnEnter()
        {
            enterTime = Time.time;
            ctx.body.gravityScale = GravityScale;
            ctx.spriteRenderer.color = Color.tomato;
            ctx.animator.Play("attack");
            PlayerAttack pa = ctx.attackScript;
            pa.HitPos.localPosition = new Vector3(1 * ctx.FaceDirection, 0, 0); 
            pa.Attack();
        }
    }
}
