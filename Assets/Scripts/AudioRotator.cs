using UnityEngine;

public class AudioRotator : MonoBehaviour
{
    [SerializeField] private GameObject[] cubes;
    private AudioSource audioSource;
    private float rotationSpeed = 10f;
    private float time = 0f;
    private int index;
    private int directionIndex = 1;

    void Start()
    {
        index = MainManager.Instance.cubeIndex;
        cubes[index].SetActive(true);
        audioSource = cubes[index].GetComponentInChildren<AudioSource>();
    }

    void Update()
    {
        time += Time.deltaTime;
        if (time >= 30)
        {
            directionIndex = -directionIndex;
            time = 0f;
        } 
        transform.Rotate(Vector3.up, directionIndex * rotationSpeed * Time.deltaTime);
    }

    public void DecreaseVolume(float vol)
    {
        if (audioSource.volume > 0)
            audioSource.volume -= vol;
    }
    public void IncreaseVolume(float vol)
    {
        if (audioSource.volume < 1)
            audioSource.volume += vol;
    }
}
