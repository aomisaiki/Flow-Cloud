using UnityEngine;

public class Winner : MonoBehaviour
{
    public PhraseHolder[] holders;
    private AudioSource audioSource;
    private ParticleSystem[] particleSystems;
    private ParticleSystem.MainModule[] mainModule;
    private int n;
    
    void Start()
    {
        n = MainManager.AMOUNT;
        audioSource = gameObject.GetComponent<AudioSource>();
    }

    public void Win()
    {
        audioSource.Play();
        for (int i = 0; i < n; i++)
        {
            particleSystems[i] = holders[i].particleEff.GetComponent<ParticleSystem>();
            mainModule[i] = particleSystems[i].main;
            mainModule[i].loop = true;
            particleSystems[i].Play();
        }
    }
}
