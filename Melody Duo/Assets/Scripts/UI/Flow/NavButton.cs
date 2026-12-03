using UI.Flow;
using UnityEngine;
using UnityEngine.UI;

namespace MelodyDuo.UI
{
    /// <summary>Navigates to another screen (or back) when the Button on this object is clicked.</summary>
    [RequireComponent(typeof(Button))]
    public sealed class NavButton : MonoBehaviour
    {
        [SerializeField] private NavAction action = NavAction.Push;
        [Tooltip("Ignored when the action is Back.")]
        [SerializeField] private ScreenId target = ScreenId.Home;

        private void Awake() => GetComponent<Button>().onClick.AddListener(Go);

        private void Go()
        {
            if (ScreenManager.Instance == null)
            {
                Debug.LogWarning("[NavButton] No ScreenManager in the scene.", this);
                return;
            }
            ScreenManager.Instance.Navigate(action, target);
        }
    }
}
