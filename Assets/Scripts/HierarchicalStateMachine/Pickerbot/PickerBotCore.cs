using UnityEngine;

namespace PickerbotStates
{
    public class PickerBotCore : EnemyCore<PickerbotStateRoot>
{
    
    public Transform Target;
    public float signedDistanceToTarget => Target.position.x - transform.position.x;
    
    public SpriteRenderer[] modulateSprites = new   SpriteRenderer[4];
    
    public Animator PickAnimator;
    public Animator TrackAnimator;
    public Sprite FriendlyHeadSprite;
    public Sprite AggressiveHeadSprite;
    public SpriteRenderer HeadSpriteRenderer;
    
    public void SetHeadSpriteAgressive(bool yes)
    {
        if (HeadSpriteRenderer is null || AggressiveHeadSprite is null || FriendlyHeadSprite is null) return;
        HeadSpriteRenderer.sprite = yes ? AggressiveHeadSprite : FriendlyHeadSprite;
    }
    
    
    public override void Start()
    {
        base.Start();
        Target  = GameObject.FindGameObjectWithTag("Player").transform;
        healthScript.DieEvent.AddListener( () => {Root.ChangeState(Root.die);});
    }

    public void ApplyWalkSpeed(float walkSpeed, float accel = 4f)
    {
        ApplyMoeveX(walkSpeed, accel);
        TrackAnimator.speed = Mathf.Abs(Velocity.x);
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

