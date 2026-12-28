using UnityEngine;

namespace EnemyStates
{
    public class GoombaStateWalk : State
    {
        
        public float moveSpeed = 5f;
        public float moveAcceleration = 2f;
        public float moveTurnAroundAccleration = 4f;
        public float moveFriction = 4f;
        public float animSpeedMultiplier = 3f;
        public AudioSource BladeSpinnAudioSource;
        private float initialVolume = 1f;
        private int direction = 1;
        
        protected override void OnProcess()
        {
            if (ctx.IsTouchingWall())
            {
                ctx.FaceDirection = -ctx.FaceDirection;
                direction = -direction;
            }
            ctx.ApplyMoeveX(direction * moveSpeed, moveAcceleration, moveTurnAroundAccleration, moveFriction);
            //ctx.animator.speed = Mathf.Max(0,ctx.Velocity.x * animSpeedMultiplier/ moveSpeed * direction);
            float bladeRotationDelta = ctx.Velocity.x * animSpeedMultiplier * Time.deltaTime * 60f;
            ctx.spinnyBlades.transform.Rotate(Vector3.forward, -bladeRotationDelta);
            float volumeAndPitch = VelocityToVolume(ctx.Velocity.x);
            BladeSpinnAudioSource.volume = volumeAndPitch;
            BladeSpinnAudioSource.pitch = volumeAndPitch;
            
        }
        protected override void OnEnter()
        {
            ctx.Modulate(Color.white);
        }
        void Start()
        {
            BladeSpinnAudioSource = GetComponent<AudioSource>();
            initialVolume = BladeSpinnAudioSource.volume;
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

        
        
        private GoombaCore ctx;
        public override void SetContext(MonoBehaviour context) => ctx ??= (GoombaCore)context;
    }
}

