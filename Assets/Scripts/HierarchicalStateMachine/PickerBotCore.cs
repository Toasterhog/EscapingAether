using EnemyStates;
using UnityEngine;

namespace EnemyStates
{
    public class PickerBotCore : EnemyCore
{
    [SerializeField] private Collider2D groundCheckCollider;
    [SerializeField] private LayerMask groundLayer;
    
    [HideInInspector] public bool Grounded;
    [HideInInspector] public bool LookingRight;
    
    
    public override void Start()
    {
        groundLayer = LayerMask.GetMask("Ground");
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

