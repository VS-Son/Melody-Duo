using MelodyDuo.UI;
using UI.Base;
using UnityEngine;

namespace UI.Screen_Root
{
    public class RankScreen : UIScreen
    {
        [SerializeField] private TabGroup tabs;

        private void Awake()
        {
            if (tabs != null) tabs.onSelected.AddListener(OnTabSelected);
        }

        private void OnTabSelected(int index)
        {
            // TODO: load Global / Friends leaderboard.
        }
    }
}
