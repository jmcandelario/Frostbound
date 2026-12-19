using UnityEngine;

public class SnowTrail : MonoBehaviour
{
    [SerializeField] ParticleSystem snowTrailParticles;

    void OnCollisionEnter2D(Collision2D collision2D)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");

        if (collision2D.gameObject.layer == layerIndex)
        {
            snowTrailParticles.Play();
        }
        
    }

    void OnCollisionExit2D(Collision2D collision2D)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");

        if (collision2D.gameObject.layer == layerIndex)
        {
            snowTrailParticles.Stop();
        }
        
    }
}
