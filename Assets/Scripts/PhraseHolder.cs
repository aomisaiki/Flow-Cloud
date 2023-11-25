using UnityEngine;

public class PhraseHolder : MonoBehaviour
{
    [Header("Phrase")]
    [SerializeField] private string desiredPhrase;
    [Header("References")]
    [SerializeField] private Storage storage;
    [SerializeField] private GameObject hintButton;
    [SerializeField] private Winner winner;
    [Header("Socket holders")]
    [SerializeField] private GameObject defHolder;
    [SerializeField] private GameObject openHolder;
    [SerializeField] private GameObject hintHolder;
    [Header("Effects")]
    [SerializeField] private AudioSource audioSource;
    public GameObject particleEff;
    // [SerializeField] private GameObject particleEff;
    [Header("Materials")]
    [SerializeField] private Material defMaterial;
    [SerializeField] private Material setMaterial;
    [Header("Values")]
    [SerializeField] private int index;
    private string currentPhrase = "";
    private int n;
    private int amount;
    private int[] openLetters = {0,1,0,0,1,0,1,0};
    private bool win = false;

    void Start()
    {
        amount = MainManager.AMOUNT;

        n = desiredPhrase.Length;
        if (MainManager.Instance.phrases[index] == 1)
        {
            hintHolder.SetActive(false);
            defHolder.SetActive(false);
            hintButton.SetActive(false);
            openHolder.SetActive(true);
            gameObject.GetComponent<MeshRenderer>().material = setMaterial;
            currentPhrase = desiredPhrase;
        }
        else if (MainManager.Instance.hints[index] == 1)
        {
            openHolder.SetActive(false);
            defHolder.SetActive(false);
            hintButton.SetActive(false);
            hintHolder.SetActive(true);
            for (int i = 0; i < n; i++)
            {
                if (openLetters[i] == 1)
                    currentPhrase += desiredPhrase[i];
                else
                    currentPhrase += (i+1).ToString();
            }
        }
        else
        {
            openHolder.SetActive(false);
            hintHolder.SetActive(false);
            defHolder.SetActive(true);
            hintButton.SetActive(true);
            for(int i = 0; i < n; i++)
                currentPhrase += (i+1).ToString();
        }
    }

    public void SetPhrase(string socket, string letter)
    {
        if (win) return;
        currentPhrase = currentPhrase.Replace(socket,letter);
        if (currentPhrase == desiredPhrase)
        {
            MainManager.Instance.phrases[index] = 1;
            for (int i = 0; i < amount; i++)
            {
                if (MainManager.Instance.phrases[i] == 0)
                    break;
                if (i == amount-1)
                {
                    gameObject.GetComponent<MeshRenderer>().material = setMaterial;
                    hintButton.SetActive(false);
                    audioSource.Play();
                    win = true;
                    winner.Win();
                    return;
                }
            }
            particleEff.GetComponent<ParticleSystem>().Play();
            gameObject.GetComponent<MeshRenderer>().material = setMaterial;
            audioSource.Play();
            hintButton.SetActive(false);
        }
    }

    public void DeleteLetter(string socket)
    {
        int x = int.Parse(socket);
        string newCurrent = "";
        for(int i = 0; i < n; i++)
        {
            if (x == i+1)
                newCurrent += socket;
            else
                newCurrent += currentPhrase[i];
        }
        currentPhrase = newCurrent;
        gameObject.GetComponent<MeshRenderer>().material = defMaterial;
    }

    public void Hint()
    {
        if(MainManager.Instance.Points >= 100)
        {
            storage.Unlock();
            MainManager.Instance.hints[index] = 1;
            defHolder.SetActive(false);
            hintHolder.SetActive(true);
            hintButton.SetActive(false);
            currentPhrase = "";
            for(int i = 0; i < n; i++)
            {
                if(openLetters[i] == 1)
                    currentPhrase += desiredPhrase[i];
                else
                    currentPhrase += (i+1).ToString();
            }
        }
        else
            storage.Locked();
    }
}
