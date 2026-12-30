using UnityEngine;
using UnityEngine.EventSystems;

namespace CityExplorer
{
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [SerializeField] private RectTransform handle;
        [SerializeField] private float radius = 70f;
        public Vector2 Value { get; private set; }

        public void OnPointerDown(PointerEventData eventData) => UpdateValue(eventData);
        public void OnDrag(PointerEventData eventData) => UpdateValue(eventData);

        public void OnPointerUp(PointerEventData eventData)
        {
            Value = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
        }

        private void UpdateValue(PointerEventData eventData)
        {
            RectTransform rect = (RectTransform)transform;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position, eventData.pressEventCamera, out Vector2 local))
            {
                Value = Vector2.ClampMagnitude(local / Mathf.Max(1f, radius), 1f);
                if (handle != null) handle.anchoredPosition = Value * radius * 0.55f;
            }
        }
    }

    public class HoldActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public CityPlayerController player;
        public bool jumpOnPress;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (player == null) return;
            if (jumpOnPress) player.RequestJump();
            else player.SetRunning(true);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (player != null && !jumpOnPress) player.SetRunning(false);
        }

        private void OnDisable()
        {
            if (player != null && !jumpOnPress) player.SetRunning(false);
        }
    }
}
