using System.Collections.Generic;
using UI.Core;
using UnityEngine;

namespace UI.Config
{
    [CreateAssetMenu(fileName = "ScreenUIConfig", menuName = "ScriptableObjects/ListConfig/ScreenUIConfig")]
    public class UIListScreenConfig : ScriptableObject
    {
        public List<UIScreenConfig> screenUIConfigs = new();
    }
}
