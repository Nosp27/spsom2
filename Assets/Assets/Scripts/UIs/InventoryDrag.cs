using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Scripts.UIs
{
    public class InventoryDrag : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
    {
        public RectTransform home;
        public string resourcePath;
        
        public RectTransform rt;
    
        public UnityEvent<InventoryDrag> OnDragStart = new();
        public UnityEvent<InventoryDrag> OnDragEnd = new();

        public void OnDrag(PointerEventData eventData)
        {
            rt.position = eventData.pointerCurrentRaycast.worldPosition;
            rt.localRotation = Quaternion.Euler(0, 0, Mathf.Clamp(3 * eventData.delta.x, -30f, 30f));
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
            OnDragEnd.Invoke(this);
            SyncShadow(false);
        }

        public void MoveToHomePosition(bool tween)
        {
            MoveToPosition(home.anchoredPosition, true, tween);
        }
        
        public void MoveToPosition(Vector2 pos, bool useAnchoredPosition, bool tween)
        {
            if (useAnchoredPosition)
            {
                if (tween)
                    rt.DOAnchorPos(pos, 0.1f);
                else rt.anchoredPosition = pos;
            }
            else
            {
                if (tween)
                    rt.DOMove(pos, 0.1f);
                else rt.position = pos;
            }
            rt.localRotation = Quaternion.identity;
        }

        public void SyncShadow(bool on)
        {
            var shadow = GetComponent<Shadow>();
            if (!shadow)
                return;
            shadow.enabled = on;
        }
    }
}