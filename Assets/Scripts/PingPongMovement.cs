using UnityEngine;

public class PingPongMovement : MonoBehaviour
{
    [SerializeField] private float duration = 2f;
    [SerializeField] private float range = 10f;
    [SerializeField] private bool movingUp;
    private Vector3 startPosition;
    private float timer;

    void Start()
    {
        startPosition = transform.localPosition;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (movingUp)
        {
            float t = Mathf.Clamp01(timer / duration);
            float currentHeight = Mathf.Lerp(0f, range, t);
            transform.localPosition = startPosition + Vector3.up * currentHeight;

            if (timer >= duration)
            {
                timer = 0f;
                movingUp = false;
            }
        }
        else
        {
            float t = Mathf.Clamp01(timer / duration);
            float currentHeight = Mathf.Lerp(range, 0f, t);
            transform.localPosition = startPosition + Vector3.up * currentHeight;

            if (timer >= duration)
            {
                timer = 0f;
                movingUp = true;
            }
        }
    }
}
