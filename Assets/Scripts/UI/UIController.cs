using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class UIController : MonoBehaviour
    {
        public TextMeshProUGUI turnText;
        public TextMeshProUGUI scoreText;
        public Image dimOverlay;

        private void Start()
        {
            UIManager.Instance.SetUIController(this);
        }

        public void UpdateTurnText(int turn)
        {
            turnText.text = $"Turn - {turn}";
        }

        public void UpdateBreakScoreText(int score)
        {
            scoreText.text = $"Score: {score}";
        }

        public void SetDimOverlay(bool isActive)
        {
            dimOverlay.gameObject.SetActive(isActive);
        }
    }
}