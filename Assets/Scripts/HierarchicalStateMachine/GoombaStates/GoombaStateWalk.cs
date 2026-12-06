using UnityEngine;

namespace EnemyStates
{
    public class GoombaStateWalk : State
    {
        public Collider2D wallDetectCollider;
        public LayerMask wallDetectLayer;
        public GameObject spinnyBlades;
        public float moveSpeed = 7f;
        public float moveAcceleration = 50f;
        public float moveTurnAroundAccleration = 90f;
        public float moveFriction = 40f;
        public float animSpeedMultiplier = 2f;
        public AudioSource BladeSpinnAudioSource;
        private float initialVolume = 1f;
        
        private int direction = 1;
        //temp
        private float immuneDur = 0.25f;
        
        protected override void OnProcess()
        {
            if (wallDetectCollider.IsTouchingLayers(wallDetectLayer) )
            {
                direction = -direction;
                //ctx.spriteRenderer.flipX = direction < 0;
                wallDetectCollider.offset = new Vector2(Mathf.Abs(wallDetectCollider.offset.x) * direction, wallDetectCollider.offset.y);
            }
            ctx.ApplyMoeveX(direction * moveSpeed, moveAcceleration, moveTurnAroundAccleration, moveFriction);
            //ctx.animator.speed = Mathf.Max(0,ctx.Velocity.x * animSpeedMultiplier/ moveSpeed * direction);
            float bladeRotationDelta = ctx.Velocity.x * animSpeedMultiplier;
            spinnyBlades.transform.Rotate(Vector3.forward, -bladeRotationDelta);
            float volumeAndPitch = VelocityToVolume(ctx.Velocity.x);
            BladeSpinnAudioSource.volume = volumeAndPitch;
            BladeSpinnAudioSource.pitch = volumeAndPitch;

            if (immuneDur > 0)
            {
                immuneDur -= Time.deltaTime;
                if (immuneDur <= 0f)
                {
                    ctx.spriteRenderer.color = Color.white;
                    spinnyBlades.GetComponent<SpriteRenderer>().color = Color.white;
                }
            }
            
        }
        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.white;
            ctx.healthScript.HurtEvent.AddListener( () =>
            {
                ctx.spriteRenderer.color = Color.red;
                spinnyBlades.GetComponent<SpriteRenderer>().color = Color.red;
                immuneDur = 0.25f;
            });
        }

        public override State GetInitialState() => null;
        public override State[] GetCildStates()
        {
            return new State[] {};
        }

        public float VelocityToVolume(float vel)
        {
            return Mathf.Clamp(0.2f + Mathf.Abs(vel) * 0.4f, 0, 1f) * initialVolume;
        }

        void Start()
        {
            BladeSpinnAudioSource = GetComponent<AudioSource>();
            initialVolume = BladeSpinnAudioSource.volume;
        }
        
        private EnemyCore<GoombaStateWalk> ctx;
        public override void SetContext(MonoBehaviour context) => ctx ??= (EnemyCore<GoombaStateWalk>)context;
    }
}

