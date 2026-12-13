using UnityEngine;

namespace PickerbotStates
{
    public class PickerBotCore : EnemyCore<PickerbotStateRoot>
{
    [HideInInspector] public float FaceDirection {get => spriteRenderer.flipX ? -1 : 1; set => spriteRenderer.flipX = value < 0;}
    public Transform Target;
    public float signedDistanceToTarget => Target.position.x - transform.position.x;
    
    public override void Start()
    {
        Target  = GameObject.FindGameObjectWithTag("Player").transform;
        base.Start();
    }
    
}
}

