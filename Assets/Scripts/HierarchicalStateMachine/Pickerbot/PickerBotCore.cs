using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace PickerbotStates
{
    public class PickerBotCore : EnemyCore<PickerbotStateRoot>
{
    
    public Transform Target;
    public float signedDistanceToTarget => Target.position.x - transform.position.x;
    
    public SpriteRenderer[] modulateSprites = new SpriteRenderer[4];
    
    public Animator PickAnimator;
    public Animator TrackAnimator;
    public Sprite FriendlyHeadSprite;
    public Sprite AggressiveHeadSprite;
    public SpriteRenderer HeadSpriteRenderer;
    public BoxCollider2D VisionSensor;
    public Light2D AntennaLight;
    
    public void SetHeadSpriteAgressive(bool yes)
    {
        //if (HeadSpriteRenderer is null || AggressiveHeadSprite is null || FriendlyHeadSprite is null || AntennaLight is null) return;
        HeadSpriteRenderer.sprite = yes ? AggressiveHeadSprite : FriendlyHeadSprite;
        AntennaLight.color = yes ? Color.red : new Color(0.2f, 0.4f, 0.75f);
    }
    
    
    public override void Start()
    {
        base.Start();
        Target  = GameObject.FindGameObjectWithTag("Player").transform;
        healthScript.DieEvent.AddListener( () => {Root.ChangeState(Root.die);});
        StartCoroutine(CheckPlayerInVisionRange());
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
    
    public bool PlayerIsInVisionRange { get; set; }

    private IEnumerator CheckPlayerInVisionRange()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.5f);
            PlayerIsInVisionRange = VisionSensor.OverlapPoint(Target.position);
        }
    }

}
}

