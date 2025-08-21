using System.Collections.Generic;
using UnityEngine;

namespace Elindery.Configs.Cutting
{
    [CreateAssetMenu(fileName = "CuttingConfigs", menuName = "Scriptable Objects/CuttingConfigs")]
    public class CuttingConfigs : ScriptableObject
    {
        public List<CuttingConfig> Data;
    }
}
