using System;

namespace Item
{
    [System.Serializable]
    public class ItemData
    {
        public string itemName;
        public string description;

        private Action applyAction;

        public ItemData(string itemName, string description, Action applyAction)
        {
            this.itemName = itemName;
            this.description = description;
            this.applyAction = applyAction;
        }

        public void Apply()
        {
            applyAction?.Invoke();
        }
    }
}