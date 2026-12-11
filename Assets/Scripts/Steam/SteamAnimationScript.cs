using UnityEngine;

public class SteamAnimationScript : MonoBehaviour
{
    public ParticleSystem partical;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void Steam(int EM)
    {
        partical.Emit(EM);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
