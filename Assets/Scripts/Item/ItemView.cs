using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Item
{
    public class ItemView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI itemName;
        [SerializeField] private TextMeshProUGUI description;

        private ItemData itemData;

        public event Action OnSelected;

        public void Initialize(ItemData data)
        {
            itemData = data;

            itemName.text = itemData.itemName;

            GetComponent<Button>().onClick.RemoveListener(Select);
            GetComponent<Button>().onClick.AddListener(Select);
        }

        public void Select()
        {
            itemData.Apply();
            OnSelected?.Invoke();
        }
    }
}