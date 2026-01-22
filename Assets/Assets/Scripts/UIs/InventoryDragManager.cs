using System.Collections.Generic;
using Assets.Scripts.Narrative;
using UnityEngine;

namespace Assets.Scripts.UIs
{
    public class InventoryDragManager : MonoBehaviour
    {
        class DraggableAttachment
        {
            public InventoryDrag d;
            public InventoryModuleCell c;
        }

        public InventoryDrag[] draggables;
        public InventoryModuleCell[] cells;
        private List<DraggableAttachment> attachments = new();

        public void Start()
        {
            draggables = GetComponentsInChildren<InventoryDrag>();
            cells = GetComponentsInChildren<InventoryModuleCell>();
            foreach (var d in draggables)
            {
                d.OnDragStart.AddListener(AnyDragStartListener);
                d.OnDragEnd.AddListener(AnyDragEndListener);
            }
        }

        private void AnyDragStartListener(InventoryDrag d)
        {
            SetHighlights(d);
        }

        private void AnyDragEndListener(InventoryDrag d)
        {
            SetHighlights(null);
            MaybeDetach(d);

            bool attachOk = false;
            foreach (var c in cells)
            {
                if (c.IsPointerOver)
                {
                    attachOk = Attach(d, c);
                    break;
                }
            }
            
            if (!attachOk)
            {
                d.MoveToSlotPosition();
            }
        }

        private bool Attach(InventoryDrag d, InventoryModuleCell c)
        {
            foreach (var att in attachments)
            {
                if (att.c == c)
                {
                    return false;
                }
            }

            if (!Fits(d, c))
            {
                return false;
            }

            d.MoveToPosition(c.GetComponent<RectTransform>().anchoredPosition, true);
            attachments.Add(new DraggableAttachment { d = d, c = c });
            c.active = false;
            return true;
        }

        private void MaybeDetach(InventoryDrag d)
        {
            foreach (var att in attachments)
            {
                if (att.d == d)
                {
                    attachments.Remove(att);
                    att.c.active = true;
                    d.MoveToSlotPosition();
                    break;
                }
            }
        }

        private bool Fits(InventoryDrag d, InventoryModuleCell c)
        {
            var ld = d.GetComponent<GameEventLabels>().labels;
            var lc = c.GetComponent<GameEventLabels>().labels;
            if (lc.size == "big")
            {
                return true;
            }
            
            if (ld.size == "small")
            {
                return true;
            }
            
            if (lc.size == "medium")
            {
                return ld.size == "medium";
            }

            return false;
        }

        public void SetHighlights(InventoryDrag d)
        {
            foreach (var c in cells)
            {
                bool target = c.active && d != null && Fits(d, c);
                c.ToggleHighlight(target);
            }
        }
    }
}