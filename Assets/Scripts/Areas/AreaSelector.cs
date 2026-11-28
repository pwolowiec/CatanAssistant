using System;
using UnityEngine;
using UnityEngine.UI;

namespace Areas
{
    public class AreaSelector : MonoBehaviour
    {
        public event Action Selected;

        public Button SelectButton;

        public bool Selectable
        {
            get { return SelectButton.interactable; }
            set { SelectButton.interactable = value; }
        }
        
        private void Start()
        {
            SelectButton.onClick.AddListener(Select);
            Selectable = false;
        }

        private void Select()
        {
            Selected?.Invoke();
        }
    }
}
