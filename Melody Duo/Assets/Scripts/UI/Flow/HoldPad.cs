using UnityEngine;
using UnityEngine.EventSystems;

namespace MelodyDuo.UI
{
    /// <summary>Pressable pad: tracks whether a pointer is holding it and gives a small press feedback.</summary>
    public sealed class HoldPad : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private float pressedScale = 0.92f;

        private int _pointer = int.MinValue;

        public bool Held => _pointer != int.MinValue;

        public void OnPointerDown(PointerEventData e)
        {
            _pointer = e.pointerId;
            transform.localScale = Vector3.one * pressedScale;
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (e.pointerId == _pointer) Release();
        }

        public void Release()
        {
            _pointer = int.MinValue;
            transform.localScale = Vector3.one;
        }

        private void OnDisable() => Release();
    }
}
