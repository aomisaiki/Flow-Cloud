using UnityEngine;

public class SongsLibrary : MonoBehaviour
{
    [SerializeField] private Spawner spawner;
    public AudioSource[] songs;
    public ScrollViewItem[] items;
    public int current = 0;

    public void ChooseTrack(int track)
    {
        items[current].selected = false;
        items[track].selected = true;
        songs[current].Stop();
        songs[track].volume = 0.5f;
        songs[track].Play();
        current = track;
    }
    public void StartTheGame()
    {
        songs[current].Stop();
        songs[current].volume = 1f;
        spawner.audioSource = songs[current];
        spawner.threshold = items[current].threshold;
    }
}
