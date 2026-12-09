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
    public abstract class UIScreen: UIBase{};
    public abstract class UIPopup: UIBase {}
    public abstract class UICommon: UIBase {}

}
