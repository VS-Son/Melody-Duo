using System.Collections.Generic;
using UI.Core;
using UnityEngine;

namespace UI.State
{
    public class UIStateMachine : MonoBehaviour
    {
        public static UIScreenType? CurrentScreen =>  UIManager.CurrentScreen;
        public static UIScreenType? PreviousScreen => UIManager.PreviousScreen;

        private void Start()
        {
            ChangeState(UIScreenType.HomeScreen);
        }

        private static readonly Stack<UIScreenType> History = new();

        private const UIScreenType RootScreen = UIScreenType.HomeScreen;

        public static void ChangeState(UIScreenType state)
        {
            OpenState(state, true);
        }

        /// <summary>Close the top popup if there is one, otherwise go to the previous screen.</summary>
        public static void BackState()
        {
            if (UIManager.CloseTopPopup()) return;
            while (History.Count > 0)
            {
                if (OpenState(History.Pop(), false)) return;
            }
        }

        public static bool CanGoBack => History.Count > 0;

        public static void ClearHistory() => History.Clear();

        private static bool OpenState(UIScreenType state, bool addToHistory)
        {
            // Overlay screens are not places to go back to.
            var from = UIManager.BaseScreen;
            if (UIManager.OpenScreen(state) == null) return false;

            if (state == RootScreen) History.Clear();
            else if (addToHistory && !UIManager.IsOverlay(state) && from.HasValue && from.Value != state) History.Push(from.Value);
            return true;
        }

        public static bool IsState(UIScreenType type)
        {
            return CurrentScreen == type;
        }
    }
}
