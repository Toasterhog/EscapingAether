using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public int Damage = 1;
    public Transform HitPos;
    public LayerMask HitLayers;
    private Health playerheathscript;
    [SerializeField] private string TagToAtack;
    public bool DoesContactDamage;
    public bool DoesTriggerDamage;

    public void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(HitPos.position, 1, HitLayers);
        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject.CompareTag(TagToAtack))
            {
                if(playerheathscript == null)  playerheathscript = hit.gameObject.GetComponent<Health>();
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
        if (DoesContactDamage && collision.gameObject.CompareTag(TagToAtack))
        {
            playerheathscript = collision.gameObject.GetComponent<Health>();
            playerheathscript.TakeDamage(Damage);
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (DoesTriggerDamage && other.gameObject.CompareTag(TagToAtack))
        {
            if(playerheathscript == null)  playerheathscript = other.gameObject.GetComponent<Health>();
            playerheathscript.TakeDamage(Damage);
        }
    }
    
   
    
}
