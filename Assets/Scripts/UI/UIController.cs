using TMPro;
using UnityEngine;

namespace UI
{
    public class UIController : MonoBehaviour
    {
        public TextMeshProUGUI turnText;
        public TextMeshProUGUI scoreText;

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
    }
}