using UnityEngine;

public class CloudSpawner : MonoBehaviour
{
    [SerializeField] private GameObject cloud;
    private float time;
    private float lifetime = 100f;
    void Start()
    {
        GameObject cloud1 = Instantiate(cloud);
        Destroy(cloud1, lifetime);
        time = 0;
    }
    void Update()
    {
        time += Time.deltaTime;
        if (time >= 50)
        {
            GameObject cloud1 = Instantiate(cloud);
            Destroy(cloud1, lifetime);
            time = 0;
        }
    }
}
