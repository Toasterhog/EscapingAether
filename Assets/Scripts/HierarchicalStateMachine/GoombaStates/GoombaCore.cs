using UnityEngine;

namespace EnemyStates
{
    public class GoombaCore : EnemyCore<GoombaStateWalk>
    {
        public Collider2D wallDetectCollider;
        public LayerMask wallDetectLayer;
        public GameObject spinnyBlades;
        public SpriteRenderer[] modulateSprites = new   SpriteRenderer[3];
        public override void Modulate(Color color)
        {
            foreach(SpriteRenderer sr in modulateSprites)
            {
                sr.color = color;
            }
        }

        public override void Start()
        {
            modulateSprites = new[]
            {
                spriteRenderer,
                spinnyBlades.GetComponent<SpriteRenderer>()
            };
            healthScript.HurtEvent.AddListener( () => { Modulate(Color.red); });
            healthScript.NotImmuneAnymoreEvent.AddListener( () => { Modulate(Color.white); });
            base.Start();
        }

        public bool IsTouchingWall()
        {
            return wallDetectCollider.IsTouchingLayers(wallDetectLayer);
        }
    }
}