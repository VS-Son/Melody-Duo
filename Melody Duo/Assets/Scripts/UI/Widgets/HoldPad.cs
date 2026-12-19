using UnityEngine;
using UnityEngine.EventSystems;

namespace MelodyDuo.UI
{
    public sealed class HoldPad : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [SerializeField] private float pressedScale = 0.92f;

        private int _pointer = int.MinValue;

        public bool Held => _pointer != int.MinValue;

        /// <summary>Screen position of the finger holding the pad (it may have moved off the pad).</summary>
        public Vector2 Position { get; private set; }

        public void OnPointerDown(PointerEventData e)
        {
            _pointer = e.pointerId;
            Position = e.position;
            transform.localScale = Vector3.one * pressedScale;
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (e.pointerId == _pointer) Release();
        }

        public void OnDrag(PointerEventData e)
        {
            if (e.pointerId == _pointer) Position = e.position;
        }

        public void Release()
        {
            _pointer = int.MinValue;
            transform.localScale = Vector3.one;
        }

        private void OnDisable() => Release();
    }
}
