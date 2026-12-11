using System.Collections;
using UnityEngine;

public class ActorManager : MonoBehaviour
{
    public static ActorManager Instance { get; private set; }

    #region Brick Variables
    [SerializeField] private Transform brickRows;
    [SerializeField] private int maxBrickLife = 3;
    [SerializeField] private BoxCollider brickArea;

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
            int life = Random.Range(0, maxBrickLife + 1);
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

    public void SetBrickAreaEnabled(bool isVisible)
    {
        brickArea.enabled =isVisible;
    }

    public bool IsAimPositionInsideBrickArea(Vector3 aimPosition)
    {
        return brickArea.bounds.Contains(aimPosition);
    }
    #endregion
}
