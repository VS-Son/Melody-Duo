using System;
using TMPro;
using UI.Base;
using UI.Core;
using UnityEngine;

namespace UI.Popup_Root
{
    /// <summary>
    /// A question or a message: title, picture, two lines, one or two buttons. Every such popup is its own prefab with
    /// this script (Quit, Sure, Restart, NoInternet, Coins, AdUnavailable, CoinsAdded, Unlock).
    /// </summary>
    public class MessagePopup : UIPopup
    {
        [SerializeField] private TextMeshProUGUI titleLabel;
        [SerializeField] private TextMeshProUGUI line1;
        [SerializeField] private TextMeshProUGUI line2;
        [Tooltip("Coins on the button (Coins, Unlock). Empty = the button has none.")]
        [SerializeField] private TextMeshProUGUI amountLabel;

        private Action _confirm, _cancel;

        /// <summary>Open a message popup. confirm: the main button. cancel: the other button and the X (null = just close).</summary>
        public static MessagePopup Ask(UIPopupType type, Action confirm, Action cancel = null)
        {
            var popup = UIManager.OpenPopup(type) as MessagePopup;
            if (popup == null) return null;
            popup._confirm = confirm;
            popup._cancel = cancel;
            return popup;
        }

        public MessagePopup Title(string text)
        {
            titleLabel.text = text;
            return this;
        }

        public MessagePopup Lines(string first, string second)
        {
            line1.text = first;
            line2.text = second;
            return this;
        }

        public MessagePopup Amount(string text)
        {
            if (amountLabel != null) amountLabel.text = text;
            return this;
        }

        public override void Close()
        {
            _confirm = _cancel = null;
            base.Close();
        }

        public void OnClickConfirm() => Answer(_confirm);

        public void OnClickCancel() => Answer(_cancel);

        // Closed first: the answer may open another popup, or this one again.
        private void Answer(Action action)
        {
            UIManager.ClosePopup(this);
            action?.Invoke();
        }
    }
}
