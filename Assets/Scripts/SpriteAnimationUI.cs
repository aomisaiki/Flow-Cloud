using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SpriteAnimationUI : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private float speed = 0.05f;
    private int indexSprite;
    private Coroutine coroutineAnim;

    void Start()
    {
        StartCoroutine(PlayAnimUI());
    }
    IEnumerator PlayAnimUI()
    {
        yield return new WaitForSeconds(speed);
        if (indexSprite >= sprites.Length)
        {
            indexSprite = 0;
        }
        image.sprite = sprites[indexSprite];
        indexSprite += 1;
        coroutineAnim = StartCoroutine(PlayAnimUI());
    }
}