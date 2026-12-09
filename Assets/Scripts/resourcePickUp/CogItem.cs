using UnityEngine;

public class CogItem : MonoBehaviour
{
    public Rigidbody2D Body;
    public string CanPickUpTag = "Player";
    public float PickUpForce = 5f;
    private Transform PlayerTrans;
    private float colliderRadius = 0.5f;

    void Start()
    {
        enabled = false;
    }
    void Update()
    {
        Vector2 force = (PlayerTrans.position - transform.position);
        if (force.sqrMagnitude <= colliderRadius * colliderRadius + 0.01f)
        {
            CogInventory inventory = PlayerTrans.gameObject.GetComponent<CogInventory>();
            if (inventory.CanPickUpCog())
            {
                inventory.AddCogg();
                Destroy(gameObject);
            }
        }
        else
        {
            force.Normalize();
            Body.AddForce(force * PickUpForce);
        }
    }
    

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag(CanPickUpTag))
        {
            enabled = true;
            PlayerTrans = other.transform;
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag(CanPickUpTag))
        {
            enabled = false;
        }
    }
}
