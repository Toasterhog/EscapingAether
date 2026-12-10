using UnityEngine;

namespace PlayerStates
{
    public class Heal : PlayerState
    {
        [SerializeField] private ParticleSystem _particleSystem;
        [SerializeField] private AudioSource healChargeSound;
        [SerializeField] private AudioSource healSuccessSound;
        private float enterTime = 4f;
        [SerializeField] private float StateDuration;
        protected override void OnProcess()
        {
            if(!ctx.HealInput) //cancel
            {
                ChangeState(GroundedState);
                healChargeSound.Stop();
            }
            if (enterTime + StateDuration < Time.time) //success
            {
                if (ctx.playerHealthScript.CanHeal() && ctx.cogInventory.NumCogs > 0)
                {
                    ctx.cogInventory.RemoveCog();
                    ctx.playerHealthScript.Heal();
                    healSuccessSound.Play();
                }
                ChangeState(GroundedState);
            }
        }

        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.deepPink;
            ctx.animator.Play("jump");
            ctx.Velocity = Vector2.zero;
            _particleSystem.Play();
            healChargeSound.Play();
            enterTime = Time.time;
        }

        protected override void OnExit()
        {
            _particleSystem.Stop();
        }
    }
}

