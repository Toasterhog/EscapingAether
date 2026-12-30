using System.Collections.Generic;
using UnityEngine;

public class DamageTriggerColliderPlayer : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D hit)
    {
        Debug.LogError("triggerEnter      >->       "+ hit);
        Debug.DrawLine(transform.position, hit.gameObject.transform.position, Color.red);
        if (!hit.CompareTag("Enemy")) return;
        hit.gameObject.transform.localPosition = new Vector3(hit.gameObject.transform.localPosition.x, hit.gameObject.transform.localPosition.y +1f, hit.gameObject.transform.localPosition.z);
        IHealth healthScript = hit.gameObject.GetComponent<Health>();
        if (healthScript is not null)
        {
            healthScript.TakeDamage(1);
        }
        else
        {
            healthScript = hit.gameObject.GetComponentInParent<Health>();
            healthScript?.TakeDamage(1);
            Debug.Log("gets ihealth from parent, healthScript is null? "+ (healthScript is null));
        }
        
    }

    public void Dieaaaaaahhhh() // tredje sätt
    {
        Debug.LogWarning("die run in DamageTriggerColliderPlayer");
        //Collider2D[] hits = new Collider2D[20];
        //ContactFilter2D filter = new ContactFilter2D();
        //filter.SetLayerMask(HitLayers);
        
        List<Collider2D> res = new List<Collider2D>();
        int count = gameObject.GetComponent<CircleCollider2D>().Overlap(res);
        Debug.LogWarning("hit count is " + count);
        for (int i = 0; i < count; i++)
        {
            Debug.LogWarning(res[i].name);
        }
    }
}