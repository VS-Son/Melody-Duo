using MelodyDuo.UI;
using UI.Base;
using UI.Core;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Screen_Root
{
    public class SongsScreen : UIScreen
    {
        [SerializeField] private TabGroup tabs;
        [SerializeField] private Button[] playButtons;

        private void Awake()
        {
            ScreenButton.Bind(playButtons, UIScreenType.ActionPhaseScreen);
            if (tabs != null) tabs.onSelected.AddListener(OnTabSelected);
        }

        private void OnTabSelected(int index)
        {
            // TODO: filter the song list (All / Hot / Favorite / Search) once songs come from data.
        }
    }
}
