using System;
using UnityEngine;

namespace PlayerStates
{
    public class PlayerStateIdle : PlayerState
    {
        protected override void OnProcess()
        {
            
            
        }
        protected override void OnEnter()
        {
            core.gameObject.GetComponent<SpriteRenderer>().color = Color.dodgerBlue;
        }

        public override State[] GetCildStates()
        {
            return Array.Empty<State>();
        }
    }
}

