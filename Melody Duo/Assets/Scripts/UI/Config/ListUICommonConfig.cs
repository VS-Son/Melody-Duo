using System.Collections.Generic;
using UI.Core;
using UnityEngine;

namespace UI.Config
{
    [CreateAssetMenu(fileName = "CommonUIConfig", menuName = "ScriptableObjects/ListUIConfig/CommonUIConfig")]
    public class ListUICommonConfig : ScriptableObject
    {
        public List<UICommonConfig> commonUIConfigs = new();
    }
}
