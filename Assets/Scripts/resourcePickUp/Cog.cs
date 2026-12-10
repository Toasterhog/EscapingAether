using UnityEngine;

public class Cog : MonoBehaviour
{
    private Rigidbody2D body;
    [SerializeField] private GameObject CogItemPrefab;
    public string GetsHurtTag = "Enemy";
    [Tooltip("Om hastigheten är lägre än detta kommer saker som nuddar kugghjulet inte ta skada.")]
    [SerializeField] private float NoDamageSpeed = 2.5f;
    [Tooltip("Om hastigheten är lägre än detta blir kugghjulet till sin item variant.")]
    [SerializeField] private float BecomeItemSpeed = 0.5f;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (body.linearVelocity.sqrMagnitude < BecomeItemSpeed*BecomeItemSpeed)
        {
            GameObject item = Instantiate(CogItemPrefab, transform.position, Quaternion.identity);
            item.SetActive(true);
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        Debug.Log("cog attacking coll etner");
        if (body.linearVelocity.sqrMagnitude > NoDamageSpeed*NoDamageSpeed && other.gameObject.CompareTag(GetsHurtTag))
        {
            IHealth health = other.gameObject.GetComponent<IHealth>();
            Debug.Log("cog attacking, health: "+health);
            if (health == null) return;
            health.TakeDamage(1);
        }
    }
}
