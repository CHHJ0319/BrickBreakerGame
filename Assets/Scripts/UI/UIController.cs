using TMPro;
using UnityEngine;

namespace UI
{
    public class UIController : MonoBehaviour
    {
        public TextMeshProUGUI turnText;

        private void Start()
        {
            UIManager.Instance.SetUIController(this);
        }

        public void UpdateTurnText(int turn)
        {
            turnText.text = $"Turn - {turn}";
        }
    }
}