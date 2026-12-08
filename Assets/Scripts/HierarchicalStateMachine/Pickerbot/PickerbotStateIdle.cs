using System.Collections.Generic;
using EnemyStates;
using Unity.VisualScripting;
using UnityEngine;

namespace PickerbotStates
{
    public class PickerbotStateIdle :  PickerbotState
    {
        public List<Sprite> idleSprites;

        [SerializeField] private float sinSpeed = 3f;
        [SerializeField] private float sineMul = 1f;
        [SerializeField] private float randMul = 1f;
        [SerializeField] private float stateDuration = 3f;
        [SerializeField] private Vector2 spriteDurationRandomRange;
        private float switchSpriteTime;
        private float enterStateTime;

        private Sprite GetNextSprite()
        {
            if (idleSprites.Count == 0)
            {
                Debug.LogError("idleSprites.Count == 0");
                return null;
            }
            float sinContribution = Mathf.Sin(Time.time * Mathf.PI * 2f / sinSpeed) * sineMul; // [-1..1]
            float randContribution = Random.value * randMul; // [0..1]
            float sampleValue = (sinContribution + randContribution + 1)/3f; // [0..1]
            if (sampleValue > 0.8f) ctx.spriteRenderer.flipX = !ctx.spriteRenderer.flipX;
            sampleValue *= idleSprites.Count;
            int sampleIndex = Mathf.Clamp((int)sampleValue, 0, idleSprites.Count); //floors
            return idleSprites[sampleIndex];
        }

        protected override void OnProcess()
        {
            if (switchSpriteTime <= Time.time)
            {
                if (enterStateTime + stateDuration <= Time.time)
                {
                    ChangeState(walkState);
                    return;
                }
                switchSpriteTime = Time.time + Random.Range(spriteDurationRandomRange.x,spriteDurationRandomRange.y);
                ctx.spriteRenderer.sprite = GetNextSprite();
            }
        }

        protected override void OnEnter()
        {
            enterStateTime = Time.time;
            ctx.spriteRenderer.color = new Color(0.4f, 0.5f, 1f);
            ctx.Velocity = Vector2.zero;
        }
    }
}