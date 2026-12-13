using UnityEngine;

namespace TurtleStates
{
    public class TurtleCore : EnemyCore<TurtleStateRoot>
    {

        public float FaceDirection
        {
            get => transform.localScale.x < 0 ? -1 : 1;
            set => transform.localScale = new Vector3(value < 0 ? -1f : 1f, 1, 1);
        }

        public Transform Target;
        public float signedDistanceToTarget => Target.position.x - transform.position.x;
        public Animator trackAnimator;
    
        public override void Start()
        {
            Target  = GameObject.FindGameObjectWithTag("Player").transform;
            base.Start();
        }
    
    
    }
}
    

