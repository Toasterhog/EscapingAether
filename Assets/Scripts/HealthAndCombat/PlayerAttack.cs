using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public int Damage = 1;
    public Transform HitPos;
    public LayerMask HitLayers;
    [SerializeField] private string TagToAtack;

    public void Attack()
    {
        Gizmos.DrawSphere(HitPos.position, 1f);
        Collider2D[] hits = Physics2D.OverlapCircleAll(HitPos.position, 1, HitLayers);
        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject.CompareTag(TagToAtack))
            {
                IHealth healthScript = hit.gameObject.GetComponent<Health>();
                healthScript.TakeDamage(Damage);
            }
        }
    }
    
    // void OnCollisionEnter2D(Collision2D collision)
    // {
    //     //Debug.Log("on Coll enter");
    //     if (collision.gameObject.CompareTag(TagToAtack))
    //     {
    //         //Debug.Log("on Coll enter comparetag true");
    //         IHealth healthScript = collision.gameObject.GetComponent<HealthPlayerTemp>();
    //         healthScript.TakeDamage(Damage);
    //     }
    // }
    // void OnTriggerEnter2D(Collider2D other)
    // {
    //     Debug.Log("on Trigg enter");
    //     if (other.gameObject.CompareTag(TagToAtack))
    //     {
    //         Debug.Log("on Coll enter comparetag true");
    //         if(playerheathscript == null)  playerheathscript = other.gameObject.GetComponent<Health>();
    //         playerheathscript.TakeDamage(Damage);
    //     }
    // }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
