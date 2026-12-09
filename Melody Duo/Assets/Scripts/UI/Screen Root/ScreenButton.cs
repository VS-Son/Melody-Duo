using UI.Core;
using UI.State;
using UnityEngine.UI;

namespace UI.Screen_Root
{
    /// <summary>Helpers for wiring buttons to screen changes.</summary>
    public static class ScreenButton
    {
        public static void Bind(Button button, UIScreenType target)
        {
            if (button != null) button.onClick.AddListener(() => UIStateMachine.ChangeState(target));
        }

        public static void Bind(Button[] buttons, UIScreenType target)
        {
            if (buttons == null) return;
            foreach (var b in buttons) Bind(b, target);
        }
    }
}
