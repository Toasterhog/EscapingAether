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
            if(entertime + StateDuration < Time.time) ctx.gameObject.SetActive(false);
        }

        protected override void OnEnter()
        {
            ctx.Modulate(new Color(0.5f, 0.4f, 0.2f, 0.4f));
            entertime = Time.time;
            ctx.GetComponent<CapsuleCollider2D>().enabled = false;
            Rigidbody2D rb = ctx.body;
            rb.gravityScale = 0;
            rb.linearVelocity = Vector2.zero;
        }
    }
}