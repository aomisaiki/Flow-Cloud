using UnityEngine;
using TMPro;

public class PointTracker : MonoBehaviour
{
    [SerializeField] private TMP_Text pointsText;
    [SerializeField] private AudioSource audioSource;
    private int totalPoints;
    void Start()
    {
        totalPoints = MainManager.Instance.Points;
        UpdatePointsText();
    }

    public void AddPoints(int points)
    {
        totalPoints += points;
        UpdatePointsText();
        audioSource.Play();
        MainManager.Instance.Points = totalPoints;
    }

    private void UpdatePointsText()
    {
        pointsText.text = "Points: " + totalPoints.ToString();
    }
}