using System.Collections.Generic;
using UI.Core;
using UnityEngine;

namespace UI.Config
{
    [CreateAssetMenu(fileName = "PopupUIConfig", menuName = "ScriptableObjects/ListConfig/PopupUIConfig")]
    public class ListUIPopupConfig : ScriptableObject
    {
        public List<PopupUIConfig> popupUIConfigs = new();
    }
}
