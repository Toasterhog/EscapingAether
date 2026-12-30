using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public int Damage = 1;
    public Transform HitPos;
    public LayerMask HitLayers;
    [SerializeField] private string TagToAtack;
    [SerializeField] private float HitRadious = 2f;

    private bool DoAttackThisFrame;
    public void Attack()
    {
        DoAttackThisFrame = true;

    }

    public void FixedUpdate()
    {
        if (DoAttackThisFrame)
        {
            DoAttackThisFrame = false;
            Debug.Log("     ------------  player attack run hits: ---------");
            Physics2D.SyncTransforms();
            Collider2D[] hits = Physics2D.OverlapCircleAll(HitPos.position, HitRadious, HitLayers);
            foreach (Collider2D hit in hits)
            {
                Debug.Log("      >->       "+ hit);
                if (!hit.CompareTag(TagToAtack)) return;
                hit.gameObject.transform.localPosition = new Vector3(hit.gameObject.transform.localPosition.x, hit.gameObject.transform.localPosition.y +1f, hit.gameObject.transform.localPosition.z);
                IHealth healthScript = hit.gameObject.GetComponent<Health>();
                if (healthScript is not null)
                {
                    healthScript.TakeDamage(Damage);
                }
                else
                {
                    healthScript = hit.gameObject.GetComponentInParent<Health>();
                    healthScript?.TakeDamage(Damage);
                    print("gets ihealth from parent, null? "+ healthScript is null);
                }
            }
        }
    }

    void Start()
    {
        HitPos.localScale = new Vector3(2f*HitRadious, 2f*HitRadious, 1f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(HitPos.position, HitRadious);
    }
}
