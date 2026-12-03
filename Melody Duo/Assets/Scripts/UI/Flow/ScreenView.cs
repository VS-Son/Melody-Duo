using UI.Flow;
using UnityEngine;

namespace MelodyDuo.UI
{
    /// <summary>Marks a screen root for <see cref="ScreenManager"/> and says which shared bar (<see cref="CommonUI"/>) it uses.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class ScreenView : MonoBehaviour
    {
        [SerializeField] private ScreenId id;
        [Tooltip("Shared bar shown by UI Common while this screen is open.")]
        [SerializeField] private CommonBar bar = CommonBar.None;
        [Tooltip("Header title (only used when bar = Header).")]
        [SerializeField] private string title;

        public ScreenId Id => id;
        public CommonBar Bar => bar;
        public string Title => title;
        public CanvasGroup Group => GetComponent<CanvasGroup>();
    }
}
