using UnityEngine;
using TMPro;

public class Storage : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private AudioSource unlockedAudio;
    [SerializeField] private AudioSource lockedAudio;
    public bool isPhrase;
    void Start()
    {
        text.text = "Your points:\n" + MainManager.Instance.Points.ToString();
    }

    public void Unlock()
    {
        MainManager.Instance.Points -= 100;
        text.text = "Your points:\n" + MainManager.Instance.Points.ToString();
        unlockedAudio.Play();   
    }

    public void Locked()
    {
        lockedAudio.Play();
    }
}
