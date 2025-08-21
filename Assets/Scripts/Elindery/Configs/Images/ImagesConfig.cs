using System.Collections.Generic;
using UnityEngine;

namespace Elindery.Configs.Images
{
    [CreateAssetMenu(fileName = "ImagesConfig", menuName = "Scriptable Objects/ImagesConfig")]
    public class ImagesConfig : ScriptableObject
    {
        public List<ImageConfig> Data;
    }
}
