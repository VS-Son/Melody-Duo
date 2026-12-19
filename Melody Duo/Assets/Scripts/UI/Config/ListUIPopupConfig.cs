using System.Collections.Generic;
using UnityEngine;

namespace UI.Core
{
    [CreateAssetMenu(fileName = "PopupUIConfig", menuName = "ScriptableObjects/ListConfig/PopupUIConfig")]
    public class ListUIPopupConfig : ScriptableObject
    {
        public List<PopupUIConfig> popupUIConfigs = new();
    }
}
