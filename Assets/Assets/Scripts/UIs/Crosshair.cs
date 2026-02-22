using UnityEngine;

namespace Assets.Scripts.UIs
{
    public class Crosshair : MonoBehaviour
    {
        public float spreadMultiplier = 1;
        public float sensitivity = 1;
        public float cooldown = 1;
        private float initialDistance;

        private Transform[] elements;

        private Vector3 lastCursorPosition;
        private float cursorDelta;
        private float spreadAcc;

        private float currentSpread;

        private void Start()
        {
            elements = new[]
            {
                transform.Find("up"),
                transform.Find("down"),
                transform.Find("left"),
                transform.Find("right"),
            };

            initialDistance = elements[0].localPosition.magnitude;
        }

        private void LateUpdate()
        {
            var cursorPosition = CursorController.CurrentMousePosition;
            transform.position = cursorPosition;
            cursorDelta = (cursorPosition - lastCursorPosition).magnitude;
            lastCursorPosition = cursorPosition;
            UpdateSpread();
        }

        public void UpdateSpread()
        {
            spreadAcc += cursorDelta * sensitivity * Time.deltaTime;
            spreadAcc -= Time.deltaTime * cooldown;
            spreadAcc = Mathf.Clamp(spreadAcc, 0f, 1f);
            
            currentSpread = spreadMultiplier * spreadAcc;
            currentSpread = Mathf.Clamp(currentSpread, 1f, 3f);

            foreach (var el in elements)
            {
                el.localPosition = el.localPosition.normalized * (initialDistance * currentSpread);
            }
        }
    }
}