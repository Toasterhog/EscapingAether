using UnityEngine;

public class CogItem : MonoBehaviour
{
    private Rigidbody2D body;
    public string CanPickUpTag = "Player";
    [SerializeField] private float PickUpForce = 5f;
    private Transform PlayerTrans;
    private float colliderRadius = 0.5f;

    void Start()
    {
        enabled = false;
        body = GetComponent<Rigidbody2D>();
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
            body.AddForce(force * PickUpForce);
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
