using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject[] cubes;
    [SerializeField] private Transform[] points;
    public AudioSource audioSource;
    public float threshold = 0.0025f;
    [SerializeField] private float beatInterval = 0.8f;
    [SerializeField] private GameObject resumeImg;
    [SerializeField] private GameObject pauseImg;
    public bool activated = false;
    public bool pause = false;
    private float timer = 0f;
    private float time = 0f;
    private float cubeLifetime = 7f;
    private float cubeSpeed = 7f;
    private bool trigger = false;

    void Update()
    {
        if (activated)
        {
            if (pause) return;
            time += Time.deltaTime;
            float[] samples = new float[1024];
            audioSource.GetSpectrumData(samples, 0, FFTWindow.BlackmanHarris);
            float amplitude = 0;
            for (int i = 0; i < samples.Length; i++) {
                amplitude += samples[i];
            }
            amplitude /= samples.Length;
            if (amplitude > threshold && timer <= 0) {
                timer = beatInterval;
                if (trigger)
                {
                    GameObject cube1 = Instantiate(cubes[1], points[0]);
                    GameObject cube2 = Instantiate(cubes[0], points[1]);
                    cube1.GetComponent<Cube>().speed = cubeSpeed;
                    cube2.GetComponent<Cube>().speed = cubeSpeed;
                    cube1.transform.localPosition = Vector3.zero;
                    cube2.transform.localPosition = Vector3.zero;
                    Destroy(cube1, cubeLifetime);
                    Destroy(cube2, cubeLifetime);
                    trigger = false;
                }
                else
                {
                    GameObject cube = Instantiate(cubes[Random.Range(0,2)], points[Random.Range(0,5)]);
                    cube.GetComponent<Cube>().speed = cubeSpeed;
                    cube.transform.localPosition = Vector3.zero;
                    Destroy(cube, cubeLifetime);
                }
            }
            timer -= Time.deltaTime;
            if (timer < 0) {
                timer = 0;
            }
            if (time >= 15)
            {
                if (beatInterval >= 0.65)
                    beatInterval -= 0.02f;
                trigger = true;
                time = 0;
            }
        }
        else time = 0;
    }
    public void ActivateSpawner()
    {
        audioSource.Play();
        activated = true;
    }
    public void DeactivateSpawner()
    {
        audioSource.volume = 0.5f;
        audioSource.Stop();
        activated = false;
    }

    public void PauseSpawner()
    {
        if (pause)
        {
            resumeImg.SetActive(false);
            pauseImg.SetActive(true);
            pause = false;
            audioSource.Play();
            return;
        }
        pauseImg.SetActive(false);
        resumeImg.SetActive(true);
        audioSource.Pause();
        pause = true;
    }
}
