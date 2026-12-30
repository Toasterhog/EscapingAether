using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public int Damage = 1;
    public Transform HitPos;
    public LayerMask HitLayers;
    [SerializeField] private string TagToAtack;
    [SerializeField] private float HitRadious = 2f;

    private bool DoAttackThisFrame;

    private Collider2D[] hits = new Collider2D[10];
    public GameObject DamageBox;
    
    public void Attack()
    {
        DoAttackThisFrame = true;

    }

    public void FixedUpdate()
    {
        if (DoAttackThisFrame)
        {
            DoAttackThisFrame = false;
            DamageBox.GetComponent<DamageTriggerColliderPlayer>().Dieaaaaaahhhh();
            DamageBox.SetActive(true);
            Debug.LogError("       ------------  player attack run hits: ---------");
            // Physics2D.SyncTransforms();
            // hits = Physics2D.OverlapCircleAll(HitPos.position, HitRadious, HitLayers, -1000, 1000);
            // foreach (Collider2D hit in hits)
            // {
            //     Debug.LogError("      >->       "+ hit);
            //     if (!hit.CompareTag(TagToAtack)) return;
            //     hit.gameObject.transform.localPosition = new Vector3(hit.gameObject.transform.localPosition.x, hit.gameObject.transform.localPosition.y +1f, hit.gameObject.transform.localPosition.z);
            //     IHealth healthScript = hit.gameObject.GetComponent<Health>();
            //     if (healthScript is not null)
            //     {
            //         healthScript.TakeDamage(Damage);
            //     }
            //     else
            //     {
            //         healthScript = hit.gameObject.GetComponentInParent<Health>();
            //         healthScript?.TakeDamage(Damage);
            //         Debug.Log("gets ihealth from parent, healthScript is null? "+ (healthScript is null));
            //     }
            // }
        }
        else DamageBox.SetActive(false);
    }

    void Start()
    {
        HitPos.localScale = new Vector3(2f*HitRadious, 2f*HitRadious, 1f);
        DamageBox = HitPos.gameObject;
    }
    

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(HitPos.position, HitRadious);
    }
}