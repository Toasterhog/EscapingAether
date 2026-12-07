using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public int Damage = 1;
    public Transform HitPos;
    public LayerMask HitLayers;
    private PlayerHealth playerheathscript;
    [SerializeField] private string TagToAtack;
    private TagHandle tagHandle;
    public bool DoesContactDamage = true;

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

    public void SetHitPosX(float dir)
    {
        float x = Mathf.Abs(HitPos.localPosition.x) * Mathf.Sign(dir);
        HitPos.localPosition = new Vector3(x,HitPos.localPosition.y,HitPos.localPosition.z);
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!DoesContactDamage) return;
        if (collision.gameObject.CompareTag(TagToAtack))
        {
            playerheathscript = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerheathscript == null)
            {
                Debug.LogWarning("canf find component health on health-tagged obj");
                return;
            }
            playerheathscript.TakeDamage(Damage);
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
