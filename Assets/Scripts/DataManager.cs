using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance { get; private set; }

    private int breakScore;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Initialize();
    }

    private void Initialize()
    {
        breakScore = 0;
    }

    public void AddBreakScore(int score = 1)
    {
        breakScore += score;
        UIManager.Instance.UpdateBreakScoreText(breakScore);
    }
}
