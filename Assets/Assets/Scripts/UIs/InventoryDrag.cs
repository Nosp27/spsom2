using DG.Tweening;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Scripts.UIs
{
    public class InventoryDrag : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
    {
        [ContextMenuItem("Set slot position", "SetSlotPosition")]
        [SerializeField] public Vector2 slotPosition;
        private RectTransform rt;
    
        public UnityEvent<InventoryDrag> OnDragStart = new();
        public UnityEvent<InventoryDrag> OnDragEnd = new();

        void SetSlotPosition()
        {
            print("SET");
            slotPosition = GetComponent<RectTransform>().anchoredPosition;
            EditorUtility.SetDirty(this);
        }

        void Start()
        {
            rt = GetComponent<RectTransform>();
            SyncShadow(false);
        }
    
        void Update()
        {
        
        }

        public void OnDrag(PointerEventData eventData)
        {
            rt.position = eventData.pointerCurrentRaycast.worldPosition;
            rt.localRotation = Quaternion.Euler(0, 0, eventData.delta.x);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            OnDragStart.Invoke(this);
            GetComponent<Image>().raycastTarget = false;
            SyncShadow(true);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            GetComponent<Image>().raycastTarget = true;
            // MoveToSlotPosition();
            OnDragEnd.Invoke(this);
            SyncShadow(false);
        }

        public void MoveToSlotPosition()
        {
            MoveToPosition(slotPosition, true);
        }
    
        public void MoveToPosition(Vector2 pos, bool useAnchoredPosition)
        {
            if (useAnchoredPosition)
            {
                rt.DOAnchorPos(pos, 0.1f);
            }
            else
            {
                rt.DOMove(pos, 0.1f);
            }
        }

        private void SyncShadow(bool on)
        {
            var shadow = GetComponent<Shadow>();
            if (!shadow)
                return;
            shadow.enabled = on;
        }
    }
}
