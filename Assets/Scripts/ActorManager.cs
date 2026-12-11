using System.Collections;
using UnityEngine;

public class ActorManager : MonoBehaviour
{
    public static ActorManager Instance { get; private set; }

    [SerializeField] private Transform brickRows;
    [SerializeField] private int maxLife = 3;

    #region Brick Variables
    private const float rowSpacing = 0.65f;
    private const float bottomPosition = -1.95f;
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

    #region Brick Functions
    private void InitializeBrickRow(Transform row)
    {
        foreach (Transform brick in row)
        {
            int life = Random.Range(0, maxLife + 1);
            brick.GetComponent<Actor.Brick.BrickController>().Initialize(life);
        }
    }

    public IEnumerator UpdateBrickRows()
    {
        foreach (Transform row in brickRows)
        {
            if (Mathf.Approximately(row.position.z, bottomPosition))
            {
                row.gameObject.SetActive(false);
                row.position = new Vector3(
                    row.position.x,
                    row.position.y,
                    topPosition
                );
            }
            else if (Mathf.Approximately(row.position.z, topPosition))
            {
                row.gameObject.SetActive(true);
                InitializeBrickRow(row);
                row.position += Vector3.back * rowSpacing;
            }
            else
            {
                row.position += Vector3.back * rowSpacing;
                //if (Mathf.Approximately(row.position.z, bottomPosition))
                //{
                //    row.gameObject.SetActive(false);
                //}
            }
        }

        yield return null;
    }
    #endregion
}
