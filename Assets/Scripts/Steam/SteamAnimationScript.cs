using System.Collections;
using UnityEngine;

public class SteamAnimationScript : MonoBehaviour
{
    private Animator animator;

    [SerializeField] [Range(2f,30f)]private float IntervalTime;
    [SerializeField] private float StartOffsetTime;
    
    //public ParticleSystem partical;
    void Start()
    {
        animator = GetComponent<Animator>();
        StartCoroutine(PlayAnimCoroutine());
    }

    private IEnumerator PlayAnimCoroutine()
    {
        yield return new WaitForSeconds(StartOffsetTime);
        while (true)
        {
            animator.SetTrigger("replay");
            yield return new WaitForSeconds(IntervalTime);
        }
    }

    // public void Steam(int EM)
    // {
    //     partical.Emit(EM);
    // }

    void Update()
    {
        
    }
}
