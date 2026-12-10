using System.Collections.Generic;
using UnityEngine;

namespace UI.Core
{
    [CreateAssetMenu(fileName = "CommonUIConfig", menuName = "ScriptableObjects/ListConfig/CommonUIConfig")]
    public class ListUICommonConfig : ScriptableObject
    {
        public List<UICommonConfig> commonUIConfigs = new();
    }
}
