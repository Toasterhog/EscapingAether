using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public int Damage = 1;
    public Transform HitPos;
    public LayerMask HitLayers;
    [SerializeField] private string TagToAtack;

    public void Attack()
    {
        
        Collider2D[] hits = Physics2D.OverlapCircleAll(HitPos.position, 1, HitLayers);
        Debug.Log("player attack run hits: "+ hits.Length);
        foreach (Collider2D hit in hits)
        {
            IHealth healthScript = hit.gameObject.GetComponent<Health>();
            Debug.Log("player attack run healthScript "+healthScript);
            healthScript?.TakeDamage(Damage);
        }
    }
}
