using System.Collections.Generic;
using EnemyStates;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

namespace PickerbotStates
{
    public class PickerbotStateIdle :  PickerbotState
    {
        //public List<Sprite> idleSprites;
        // [SerializeField] private float sinSpeed = 3f;
        // [SerializeField] private float sineMul = 1f;
        // [SerializeField] private float randMul = 1f;
        [FormerlySerializedAs("spriteDurationRandomRange")] [SerializeField] private Vector2 flipTimeRandomRange;
        private float flipTime;

        [SerializeField] private Vector2 stateDurationRange = Vector2.one;
        private float stateDuration;
        private float enterStateTime;

        // private Sprite GetNextSprite()
        // {
        //     if (idleSprites.Count == 0)
        //     {
        //         Debug.LogError("idleSprites.Count == 0");
        //         return null;
        //     }
        //     float sinContribution = Mathf.Sin(Time.time * Mathf.PI * 2f / sinSpeed) * sineMul; // [-1..1]
        //     float randContribution = Random.value * randMul; // [0..1]
        //     float sampleValue = (sinContribution + randContribution + 1)/3f; // [0..1]
        //     if (sampleValue > 0.8f) ctx.spriteRenderer.flipX = !ctx.spriteRenderer.flipX;
        //     sampleValue *= idleSprites.Count;
        //     int sampleIndex = Mathf.Clamp((int)sampleValue, 0, idleSprites.Count); //floors
        //     return idleSprites[sampleIndex];
        // }
        //
        // protected override void OnProcess()
        // {
        //     if (switchSpriteTime <= Time.time)
        //     {
        //         if (enterStateTime + stateDuration <= Time.time)
        //         {
        //             ChangeState(walkState);
        //             return;
        //         }
        //         switchSpriteTime = Time.time + Random.Range(spriteDurationRandomRange.x,spriteDurationRandomRange.y);
        //         ctx.spriteRenderer.sprite = GetNextSprite();
        //     }
        // }

        protected override void OnProcess()
        {
            if (enterStateTime + stateDuration <= Time.time)
            {
                ChangeState(walkState);
            }
            else if (flipTime <= Time.time)
            {
                flipTime = Time.time + Random.Range(flipTimeRandomRange.x,flipTimeRandomRange.y);
                ctx.FaceDirection = -ctx.FaceDirection;
            }
        }
        

        protected override void OnEnter()
        {
            enterStateTime = Time.time;
            stateDuration = Random.Range(stateDurationRange.x, stateDurationRange.y);
            ctx.spriteRenderer.color = new Color(0.4f, 0.5f, 1f);
            ctx.Velocity = Vector2.zero;
            ctx.PickAnimator.Play("Idle");
            ctx.TrackAnimator.speed = 0;
        }
    }
}