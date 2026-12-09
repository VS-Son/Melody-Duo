using System.Collections.Generic;
using UnityEngine;

namespace UI.Core
{
    [CreateAssetMenu(fileName = "ScreenUIConfig", menuName = "ScriptableObjects/ListConfig/ScreenUIConfig")]
    public class UIListScreenConfig : ScriptableObject
    {
        public List<UIScreenConfig> screenUIConfigs = new();
    }
}
