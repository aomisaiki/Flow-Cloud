using UnityEngine;

public class Locker : MonoBehaviour
{
    [SerializeField] private int index;
    [SerializeField] private GameObject item;
    [SerializeField] private Storage storage;

    void Start()
    {
        if (storage.isPhrase)
        {
            if (MainManager.Instance.phraseIndices[index] == 1)
            {
                gameObject.SetActive(false);
                item.SetActive(true);
            }
            else
            {
                gameObject.SetActive(true);
                item.SetActive(false);
            }
        }
        else
        {
            if (MainManager.Instance.audioIndices[index] == 1)
            {
                gameObject.SetActive(false);
                item.SetActive(true);
            }
            else
            {
                gameObject.SetActive(true);
                item.SetActive(false);
            }
        }
    }

    public void Unlock()
    {
        if (storage.isPhrase)
        {
            if (MainManager.Instance.Points >= 100)
            {
                MainManager.Instance.phraseIndices[index] = 1;
                storage.Unlock();
                item.SetActive(true);
                gameObject.SetActive(false);
            }
            else
                storage.Locked();
        }
        else
        {
            if (MainManager.Instance.Points >= 100)
            {
                MainManager.Instance.audioIndices[index] = 1;
                storage.Unlock();
                item.SetActive(true);
                gameObject.SetActive(false);
            }
            else
                storage.Locked();
        }
    }
}
