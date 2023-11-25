using System.Collections;
using UnityEngine;

public class FaderScreen : MonoBehaviour
{
    public float fadeDuration = 1f;
    [SerializeField] private Color fadeColor;
    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
        FadeIn();
    }

    public void FadeIn()
    {
        Fade(1,0);
        Invoke("Deactiv", 1.2f);
    }
    public void Deactiv()
    {
        gameObject.SetActive(false);
    }
    public void FadeOut()
    {
        Fade(0,1);
    }
    public void Fade(float alphaIn, float alphaOut)
    {
        gameObject.SetActive(true);
        StartCoroutine(FadeRoutine(alphaIn, alphaOut));
    }
    public IEnumerator FadeRoutine(float alphaIn, float alphaOut)
    {
        float timer = 0;
        while (timer <= fadeDuration)
        {
            Color newColor = fadeColor;
            newColor.a = Mathf.Lerp(alphaIn, alphaOut, timer / fadeDuration);
            rend.material.SetColor("_Color", newColor);
            timer += Time.deltaTime;
            yield return null;
        }
        Color newColor2 = fadeColor;
        newColor2.a = alphaOut;
        rend.material.SetColor("_Color", newColor2);
    }
}
