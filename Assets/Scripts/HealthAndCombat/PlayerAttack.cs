using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public int Damage = 1;
    public Transform HitPos;
    public LayerMask HitLayers;
    [SerializeField] private string TagToAtack;
    [SerializeField] private float HitRadious = 2f;

    public void Attack()
    {
        
        Collider2D[] hits = Physics2D.OverlapCircleAll(HitPos.position, HitRadious, HitLayers);
        Debug.Log("player attack run hits: "+ hits.Length);
        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag(TagToAtack)) return;
            IHealth healthScript = hit.gameObject.GetComponent<Health>();
            if (healthScript is not null)
            {
                healthScript.TakeDamage(Damage);
            }
            else
            {
                healthScript = hit.gameObject.GetComponentInParent<Health>();
                healthScript?.TakeDamage(Damage);
            }
        }
    }

    void Start()
    {
        HitPos.localScale = new Vector3(2f*HitRadious, 2f*HitRadious, 1f);
    }
}
