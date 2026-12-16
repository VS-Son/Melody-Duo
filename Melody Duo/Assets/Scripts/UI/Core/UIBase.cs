using System;
using UI.Core;
using UnityEngine;

namespace UI.Base
{
    public class UIBase : MonoBehaviour
    {
        public virtual void Open()
        {
            gameObject?.SetActive(true);
        }

        public virtual void Close()
        {
            gameObject.SetActive(false);
        }

        public virtual void OnOpened(){}
        public virtual void OnClosed(){}
        public virtual void CloseAll()
        {
            gameObject.SetActive(false);
        }
    }
    public abstract class UIScreen : UIBase
    {
        [Tooltip("Commons (UI_COMMON_ROOT) shown while this screen is open; every other common is hidden.")]
        [SerializeField] private UICommonType[] commons = Array.Empty<UICommonType>();

        public UICommonType[] Commons => commons ?? Array.Empty<UICommonType>();
        [Header("Top Bar Visible")] public bool back;
        public bool home;
        public bool avatar;
        public bool coin;
        public bool gem;
        public bool setting;
        public bool gameplayHUD;
    }
    public abstract class UIPopup: UIBase {}

    public abstract class UICommon : UIBase
    {
        public abstract UICommonType UICommonType { get; }

        public virtual void Refresh(UIScreen screen) {}
    }

}
