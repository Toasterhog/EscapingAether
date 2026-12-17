using UnityEngine;

namespace TurtleStates
{
    public class TurtleCore : EnemyCore<TurtleStateRoot>
    {

        public Transform Target;
        public float signedDistanceToTarget => Target.position.x - transform.position.x;
        public Animator trackAnimator;
        public SpriteRenderer[] modulateSprites = new   SpriteRenderer[4];
    
        public override void Start()
        {
            base.Start();
            Target  = GameObject.FindGameObjectWithTag("Player").transform;
        }
        
        public override void Modulate(Color color)
        {
            foreach(SpriteRenderer sr in modulateSprites)
            {
                sr.color = color;
            }
        }
    
    }
}
    

