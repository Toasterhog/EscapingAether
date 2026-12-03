using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public int Damage = 1;
    public Transform HitPos;
    public LayerMask HitLayers;
    private PlayerHealth playerheathscript;
    [SerializeField] private string TagToAtack;
    private TagHandle tagHandle;

    public void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(HitPos.position, 1, HitLayers);
        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject.CompareTag(TagToAtack))
            {
                if(playerheathscript == null)  playerheathscript = hit.gameObject.GetComponent<PlayerHealth>();
                playerheathscript.TakeDamage(Damage);
            }
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        //Debug.Log("on Coll enter");
        if (collision.gameObject.CompareTag(TagToAtack))
        {
            //Debug.Log("on Coll enter comparetag true");
            if(playerheathscript == null || true)  playerheathscript = collision.gameObject.GetComponent<PlayerHealth>();
            playerheathscript.TakeDamage(Damage);
            Debug.Log("player health script: " + playerheathscript);
            Debug.Log(collision);
            Debug.Log(collision.gameObject);
        }
    }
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
