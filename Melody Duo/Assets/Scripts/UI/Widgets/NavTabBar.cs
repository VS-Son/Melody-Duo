using UnityEngine;
using UnityEngine.Events;

namespace UI.Widgets
{

    public sealed class NavTabBar : MonoBehaviour
    {
        [System.Serializable]
        public class Tab
        {
            public GameObject highlight;
            public GameObject divider;
        }

        [SerializeField] private Tab[] tabs;
        [Tooltip("-1 = nothing selected at start.")]
        [SerializeField] private int selected = -1;

        public UnityEvent<int> onSelected = new UnityEvent<int>();

        public int Selected => selected;

        private void Awake() => Refresh();

        public void Select(int index)
        {
            if (index < -1 || index >= tabs.Length) return;
            bool changed = index != selected;
            selected = index;
            Refresh();
            if (changed) onSelected.Invoke(index);
        }

        private void Refresh()
        {
            for (int i = 0; i < tabs.Length; i++)
            {
                if (tabs[i].highlight != null) tabs[i].highlight.SetActive(i == selected);
                // Divider i sits between tab i and tab i + 1.
                if (tabs[i].divider != null) tabs[i].divider.SetActive(selected != i && selected != i + 1);
            }
        }
    }
}
