using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Scripts.UIs
{
    public class InventoryModuleCell : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public string[] allowedUpgrades;
        public Image stroke;

        private bool _active = true;
        private Color idleColor;

        public bool active
        {
            get => _active;
            set
            {
                _active = value;
                if (value == false)
                {
                    IsPointerOver = false;
                    stroke.color = stroke.color.WithAlpha(0);
                }
            }
        }

        public bool IsPointerOver;

        private void Start()
        {
            idleColor = stroke.color.WithAlpha(0);
            stroke.color = idleColor;
        }

        public bool CanPlaceUpgrade(string upgName)
        {
            return allowedUpgrades.Contains(upgName);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (active)
            {
                IsPointerOver = true;
                stroke.color = idleColor.WithAlpha(1);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (active)
            {
                IsPointerOver = false;
                stroke.color = idleColor;
            }
        }

        public void ToggleHighlight(bool on)
        {
            if (on)
            {
                idleColor = idleColor.WithAlpha(0.5f);
            }
            else
            {
                idleColor = idleColor.WithAlpha(0);
            }
            if (!IsPointerOver || !active)
            {
                stroke.color = idleColor;
            }
        }
    }
}