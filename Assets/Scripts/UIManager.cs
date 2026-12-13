using Item;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    private UI.UIController uiController;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void SetUIController(UI.UIController controller)
    {
        uiController = controller;
    }

    public void UpdateTurnText(int turn)
    {
        uiController.UpdateTurnText(turn);
    }

    public void UpdateBreakScoreText(int score)
    {
        uiController.UpdateBreakScoreText(score);
    }

    public void SetDimOverlay(bool isActive)
    {
        uiController.SetDimOverlay(isActive);
    }

    public void SetItemSelectionPanel(bool isActive)
    {
        uiController.SetItemSelectionPanel(isActive);
    }

    public void InitializeItems(ItemData[] items)
    {
        uiController.InitializeItems(items);
    }
}
