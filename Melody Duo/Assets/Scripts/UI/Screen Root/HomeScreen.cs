using UI.Base;
using UI.Core;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Screen_Root
{
    public class HomeScreen : UIScreen
    {
        [SerializeField] private Button playButton;
        [SerializeField] private Button coverPlayButton;
        [SerializeField] private Button songListButton;
        [SerializeField] private Button shopButton;
        [SerializeField] private Button eventButton;
        [SerializeField] private Button rankButton;
        // Reward button has no screen yet.

        private void Awake()
        {
            ScreenButton.Bind(playButton, UIScreenType.ActionPhaseScreen);
            ScreenButton.Bind(coverPlayButton, UIScreenType.ActionPhaseScreen);
            ScreenButton.Bind(songListButton, UIScreenType.SongsScreen);
            ScreenButton.Bind(shopButton, UIScreenType.ShopScreen);
            ScreenButton.Bind(eventButton, UIScreenType.EventScreen);
            ScreenButton.Bind(rankButton, UIScreenType.RankScreen);
        }
    }
}
