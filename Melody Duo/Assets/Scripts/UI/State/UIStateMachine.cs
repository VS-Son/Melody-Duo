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

        public static void BackState()
        {
            while (History.Count > 0)
            {
                if (OpenState(History.Pop(), false)) return;
            }
        }

        public static bool CanGoBack => History.Count > 0;

        public static void ClearHistory() => History.Clear();

        private static bool OpenState(UIScreenType state, bool addToHistory)
        {
            var from = CurrentScreen;
            if (UIManager.OpenScreen(state) == null) return false;

            if (state == RootScreen) History.Clear();
            else if (addToHistory && from.HasValue && from.Value != state) History.Push(from.Value);
            return true;
        }

        public static bool IsState(UIScreenType type)
        {
            return CurrentScreen == type;
        }
    }
}
