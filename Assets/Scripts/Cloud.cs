using UnityEngine;

public class Cloud : MonoBehaviour
{
    private float speed = 2f;
    private float time;

    void Update()
    {
        transform.position -= Time.deltaTime * transform.right * speed;
        time += Time.deltaTime;
    }
}
