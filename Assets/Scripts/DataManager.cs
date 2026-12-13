using Item;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance { get; private set; }

    public bool IsRewardSelected { get; private set; }

    private int breakScore;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void Initialize()
    {
        breakScore = 0;
    }

    public void AddBreakScore(int score = 1)
    {
        breakScore += score;
        UIManager.Instance.UpdateBreakScoreText(breakScore);
    }

    public void InitializeRewardItems()
    {
        IsRewardSelected = false;

        ItemData[] items =
        {
            CreateDoubleDamageBallsItem(5),
            CreateDoubleDamageBallsItem(2),
            CreateDoubleDamageBallsItem(3)
        };

        UIManager.Instance.InitializeItems(items);
    }

    private ItemData CreateDoubleDamageBallsItem(int count)
    {
        return new ItemData(
            $"Double\nDamage\n{count} Balls",
            $"Gain {count} balls that deal double damage.",
            () =>
            {
                ActorManager.Instance.CreateBalls(Actor.BallType.Double, count);
            }
        );
    }

    public void OnRewardSelected()
    {
        IsRewardSelected = true;
    }
}
