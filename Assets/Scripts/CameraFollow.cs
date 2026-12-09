using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private GameObject thingToFollow;
    [SerializeField] private float speed = 0.8f;
    
    void Update()
    {
        Vector2 move = thingToFollow.transform.position - transform.position;
        float amount = Mathf.Min(speed * move.sqrMagnitude * Time.deltaTime, 1.0f);
        transform.Translate(amount * move);
    }
    
}
