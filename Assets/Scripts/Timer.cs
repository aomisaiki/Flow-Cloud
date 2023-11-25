using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Timer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SongsLibrary songsLibrary;
    [SerializeField] private Spawner spawner;
    [Header("Buttons")]
    [SerializeField] private Button activateButton;
    [SerializeField] private Button guideButton;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button newPlayButton;
    [Header("UI")]
    [SerializeField] private PointTracker pointTracker;
    [SerializeField] private Slider timeSlider;
    [SerializeField] private ScrollRect scrollView;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text sliderText;
    private float timeLeft;

    public void StartTimer()
    {
        activateButton.gameObject.SetActive(false);
        songsLibrary.StartTheGame();
        spawner.ActivateSpawner();
        pauseButton.gameObject.SetActive(true);
        scrollView.gameObject.SetActive(false);
        guideButton.gameObject.SetActive(false);
        timeSlider.gameObject.SetActive(false);
        sliderText.gameObject.SetActive(false);
        timeLeft = timeSlider.value;
        timerText.gameObject.SetActive(true);
    }
    public void SetValue()
    {
        sliderText.text = "Timer: " + Mathf.Round(timeSlider.value).ToString() + "s";
    }

    void Update () {
        if (spawner.activated && !spawner.pause) {
            if (timeLeft > 0)
            {
                timeLeft -= Time.deltaTime;
                timerText.text = "Time Left: " + Mathf.Round(timeLeft).ToString() + "s";
            }
            else
            {
                spawner.DeactivateSpawner();
                pointTracker.gameObject.transform.localPosition = new Vector3(0,316,0);
                timerText.gameObject.transform.localPosition = new Vector3(0,732,0);
                timerText.text = "Time's up!";
                pauseButton.gameObject.SetActive(false);
                newPlayButton.gameObject.SetActive(true);
            }
        }
    }

    public void newPlay()
    {
        activateButton.gameObject.SetActive(true);
        pointTracker.gameObject.transform.localPosition = new Vector3(-2355, -336, 0);
        scrollView.gameObject.SetActive(true);
        songsLibrary.items[songsLibrary.current].selected = false;
        songsLibrary.current = 0;
        songsLibrary.songs[songsLibrary.current].Play();
        songsLibrary.items[songsLibrary.current].selected = true;
        guideButton.gameObject.SetActive(true);
        timeSlider.gameObject.SetActive(true);
        timeSlider.value = timeSlider.minValue;
        sliderText.gameObject.SetActive(true);
        sliderText.text = "Set the timer";
        timerText.gameObject.SetActive(false);
        newPlayButton.gameObject.SetActive(false);
    }
}
