using MelodyDuo.UI;
using UI.Base;
using UnityEngine;

namespace UI.Screen_Root
{
    public class ShopScreen : UIScreen
    {
        [SerializeField] private TabGroup tabs;

        private void Awake()
        {
            if (tabs != null) tabs.onSelected.AddListener(OnTabSelected);
        }

        private void OnTabSelected(int index)
        {
            // TODO: show Pack / Coin / Gem / Item list. Price buttons need IAP.
        }
    }
}
