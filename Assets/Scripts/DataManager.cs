using Item;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance { get; private set; }

    public bool IsRewardSelected { get; private set; }

    private int breakScore;
    private float skillGauge;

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
        UIManager.Instance.UpdateBreakScoreText(breakScore);

        skillGauge = 0f;
        UIManager.Instance.UpdateSkillGauge(skillGauge);
    }

    public void AddBreakScore(int score = 1)
    {
        breakScore += score;
        UIManager.Instance.UpdateBreakScoreText(breakScore);
    }

    public void AddSkillGauge(float gauge = 1)
    {
        skillGauge += gauge;
        UIManager.Instance.UpdateSkillGauge(skillGauge);
    }

    public void InitializeRewardItems()
    {
        IsRewardSelected = false;

        ItemData[] items =
        {
            CreateNormalBallsItem(5),
            CreateSkillCrystal(),
            CreateDoubleDamageBallsItem(3)
        };

        UIManager.Instance.InitializeItems(items);
    }

    public void OnRewardSelected()
    {
        IsRewardSelected = true;
    }

    private ItemData CreateNormalBallsItem(int count)
    {
        return new ItemData(
            $"Normal\nBall x{count}",
            $"Gain {count} balls.",
            () =>
            {
                ActorManager.Instance.CreateBalls(Actor.BallType.Double, count);
            }
        );
    }

    private ItemData CreateDoubleDamageBallsItem(int count)
    {
        return new ItemData(
            $"Double\nDamage\nBall x{count}",
            $"Gain {count} balls that deal double damage.",
            () =>
            {
                ActorManager.Instance.CreateBalls(Actor.BallType.Double, count);
            }
        );
    }

    private ItemData CreateSkillCrystal()
    {
        return new ItemData(
            $"Skill Crystal",
            $"A mysterious crystal that restores skill gauge.",
            () =>
            {
                
            }
        );
    }
}
