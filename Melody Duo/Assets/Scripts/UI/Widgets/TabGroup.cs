using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UI.Widgets
{

    public sealed class TabGroup : MonoBehaviour
    {
        [SerializeField] private Sprite onSprite;
        [SerializeField] private Sprite offSprite;
        [SerializeField] private Color onTextColor = Color.black;
        [SerializeField] private Color offTextColor = Color.white;
        [SerializeField] private int selected;

        public UnityEvent<int> onSelected = new UnityEvent<int>();

        private Button[] _tabs;

        public int Selected => selected;

        private void Awake()
        {
            _tabs = GetComponentsInChildren<Button>(true);
            Refresh();
        }

        public void Select(int index)
        {
            if (_tabs == null) _tabs = GetComponentsInChildren<Button>(true);
            if (index < 0 || index >= _tabs.Length || index == selected) return;
            selected = index;
            Refresh();
            onSelected.Invoke(index);
        }

        private void Refresh()
        {
            for (int i = 0; i < _tabs.Length; i++)
            {
                bool on = i == selected;
                if (_tabs[i].targetGraphic is Image img) img.sprite = on ? onSprite : offSprite;
                var label = _tabs[i].GetComponentInChildren<TextMeshProUGUI>(true);
                if (label != null) label.color = on ? onTextColor : offTextColor;
            }
        }
    }
}
