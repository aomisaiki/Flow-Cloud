using UnityEngine;

public class MainManager : MonoBehaviour
{
    public static MainManager Instance;
    public int Points = 0;
    public int cubeIndex = 0;
    public int[] audioIndices;
    public int[] phraseIndices;
    public int[] phrases;
    public int[] hints;
    public const int AMOUNT = 6;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        audioIndices = new int[AMOUNT-1];
        phraseIndices = new int[AMOUNT-1];
        phrases = new int[AMOUNT];
        hints = new int[AMOUNT];
    }
}