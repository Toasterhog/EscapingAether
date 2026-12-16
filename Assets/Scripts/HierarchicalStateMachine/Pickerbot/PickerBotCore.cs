using UnityEngine;

namespace PickerbotStates
{
    public class PickerBotCore : EnemyCore<PickerbotStateRoot>
{
    public float FaceDirection
    {
        get => transform.localScale.x < 0 ? -1 : 1;
        set => transform.localScale = new Vector3(value < 0 ? -1f : 1f, 1, 1);
    }
    public Transform Target;
    public float signedDistanceToTarget => Target.position.x - transform.position.x;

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
        Target  = GameObject.FindGameObjectWithTag("Player").transform;
        base.Start();
    }

    public void ApplyWalkSpeed(float walkSpeed)
    {
        ApplyMoeveX(walkSpeed, 70f);
        TrackAnimator.speed = walkSpeed;
    }
    
}
}

