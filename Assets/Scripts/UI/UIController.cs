using Item;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class UIController : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI turnText;
        [SerializeField] private TextMeshProUGUI scoreText;

        [SerializeField] private Image dimOverlay;

        [SerializeField] private Transform itemSelectionPanel;
        [SerializeField] private ItemView[] itemViews;

        [SerializeField] private UI.SkillGaugePanel skillGaugePanel;

        private void Start()
        {
            UIManager.Instance.SetUIController(this);
        }

        public void UpdateTurnText(int turn)
        {
            turnText.text = $"Turn {turn}";
        }

        public void UpdateBreakScoreText(int score)
        {
            scoreText.text = $"Score: {score}";
        }

        public void UpdateSkillGauge(float value)
        {
            skillGaugePanel.UpdateGauge(value);
        }

        public void SetDimOverlay(bool isActive)
        {
            dimOverlay.gameObject.SetActive(isActive);
        }

        public void SetItemSelectionPanel(bool isActive)
        {
            itemSelectionPanel.gameObject.SetActive(isActive);
        }

        public void InitializeItems(ItemData[] items)
        {
            for (int i = 0; i < 3; i++)
            {
                itemViews[i].Initialize(items[i]);
                itemViews[i].OnSelected += OnItemSelected;
            }
        }

        private void OnItemSelected()
        {
            for (int i = 0; i < 3; i++)
            {
                itemViews[i].OnSelected -= OnItemSelected;
            }

            DataManager.Instance.OnRewardSelected();
        }
    }
}