using EnemyStates;
using UnityEngine;

namespace PickerbotStates
{
    public class PickerBotCore : EnemyCore<PickerbotStateRoot>
{
    [SerializeField] private Collider2D groundCheckCollider;
    [SerializeField] private LayerMask groundLayer;
    
    [HideInInspector] public bool Grounded;
    [HideInInspector] public bool LookingRight;
    [HideInInspector] public float FaceDirection {get => spriteRenderer.flipX ? -1 : 1; set => spriteRenderer.flipX = value < 0;}
    public Transform Target;
    public float signedDistanceToTarget => Target.position.x - transform.position.x;
    
    public override void Start()
    {
        groundLayer = LayerMask.GetMask("Ground");
        Target  = GameObject.FindGameObjectWithTag("Player").transform;
        base.Start();
    }

    public override void Update()
    {
        Grounded = groundCheckCollider.IsTouchingLayers(groundLayer);
        base.Update();
    }
   


    public void FaceTowardMoveInput()
    {
        //if(Xinput != 0) spriteRenderer.flipX = Xinput < 0;
    }
}
}

