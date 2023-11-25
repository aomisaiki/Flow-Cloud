using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ScrollViewItem : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private SongsLibrary library;
    [SerializeField] private int index;
    public float threshold;
    public bool selected;

    void Update()
    {
        if (selected)
        {
            gameObject.GetComponentsInChildren<TMP_Text>()[0].color = new Color(0,0,0);
            gameObject.GetComponentsInChildren<TMP_Text>()[1].color = new Color(0,0,0);
            gameObject.GetComponent<Image>().color = new Color(1,1,1,0.5f);
        }
        else
        {
            gameObject.GetComponentsInChildren<TMP_Text>()[0].color = new Color(1,1,1);
            gameObject.GetComponentsInChildren<TMP_Text>()[1].color = new Color(1,1,1);
            gameObject.GetComponent<Image>().color = new Color(0,0,0,0.4f);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        library.ChooseTrack(index);
    }

}
