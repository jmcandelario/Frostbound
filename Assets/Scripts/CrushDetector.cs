using UnityEngine;
using UnityEngine.SceneManagement;

public class CrushDetector : MonoBehaviour
{
    [SerializeField] float restartDelay = 1f;
    [SerializeField] ParticleSystem crushParticles;

    void OnTriggerEnter2D(Collider2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");

        if (collision.gameObject.layer == layerIndex)
        {
            crushParticles.Play();
            Invoke("ReloadScene", restartDelay);
            // SceneManager.LoadScene(0);
        }
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(0);
    }
}
