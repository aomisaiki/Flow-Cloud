using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
public class LetterChecker : MonoBehaviour
{
    [SerializeField] private PhraseHolder phraseHolder;
    private XRSocketInteractor socket;
   
    void Start()
    {
        socket = GetComponent<XRSocketInteractor>();
    }
 
    public void sendLetter()
    {
        IXRSelectInteractable letter = socket.GetOldestInteractableSelected();
        phraseHolder.SetPhrase(transform.name, letter.transform.name);
    }
    public void deleteLetter()
    {
        phraseHolder.DeleteLetter(transform.name);
    }
}