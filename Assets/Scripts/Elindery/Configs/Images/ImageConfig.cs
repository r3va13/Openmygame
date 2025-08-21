using UnityEngine;

namespace Elindery.Configs.Images
{
    [CreateAssetMenu(fileName = "ImageConfig", menuName = "Scriptable Objects/ImageConfig")]
    public class ImageConfig : ScriptableObject
    {
        public Sprite Sprite;
        public CostTypes CostTypesType;
        public int Cost;

        public enum CostTypes
        {
            Free,
            Gold,
            Ad
        }
    }
}
