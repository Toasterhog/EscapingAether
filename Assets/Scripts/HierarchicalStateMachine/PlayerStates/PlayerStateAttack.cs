using UnityEngine;

namespace PlayerStates
{
    public class Attack : PlayerState
    {
        [Tooltip("Tid tills switcha tilbaka till annat state.")]
        [SerializeField] private float duration = 1f;

        [SerializeField] private AudioSource AttackSound;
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
            ctx.animator.Play("attack");
            PlayerAttack pa = ctx.attackScript;
            pa.HitPos.localPosition = new Vector3(1 * ctx.FaceDirection, 0, 0); 
            pa.Attack();
            AttackSound.Play();
        }
    }
}
