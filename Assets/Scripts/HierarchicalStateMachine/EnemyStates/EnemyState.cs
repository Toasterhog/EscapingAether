using EnemyStates;
using UnityEngine;

namespace EnemyStates
{
    public abstract class EnemyState : State
    {
        protected EnemyCore ctx;
        public override void SetContext(MonoBehaviour context) => ctx ??= (EnemyCore)context;
        
    

    }
}
