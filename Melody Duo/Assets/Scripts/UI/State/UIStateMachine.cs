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

        public static void ChangeState(UIScreenType state)
        {
            if (UIManager.OpenScreen(state) == null) return;
        }

        public static void BackState()
        {
            if (PreviousScreen.HasValue)
                ChangeState(PreviousScreen.Value);

        }

        public static bool IsState(UIScreenType type)
        {
            return CurrentScreen == type;
        }
    }
}
