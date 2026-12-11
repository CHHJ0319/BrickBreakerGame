using UnityEngine;

public class ActorManager : MonoBehaviour
{
    public static ActorManager Instance { get; private set; }

    [SerializeField] private Transform brickRows;

    #region Brick
    private const float rowSpacing = 0.65f;
    private const float bottomPosition = -2.6f;
    private const float topPosition = 2.6f;
    #endregion

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        UpdateBrickRowVisibility();
    }

    public void MoveBrickRows()
    {
        foreach (Transform row in brickRows)
        {
            if (Mathf.Approximately(row.position.z, bottomPosition))
            {
                row.position = new Vector3(
                    row.position.x,
                    row.position.y,
                    topPosition
                );
            }
            else
            {
                row.position += Vector3.back * rowSpacing;
            }

            UpdateBrickRowVisibility();
        }
    }

    private void UpdateBrickRowVisibility()
    {
        foreach (Transform row in brickRows)
        {
            bool isVisible =
            !Mathf.Approximately(row.position.z, bottomPosition) &&
            !Mathf.Approximately(row.position.z, topPosition);

            row.gameObject.SetActive(isVisible);
        }
    }
}
