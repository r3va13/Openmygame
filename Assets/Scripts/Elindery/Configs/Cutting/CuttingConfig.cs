using UnityEngine;

namespace Elindery.Configs.Cutting
{
    [CreateAssetMenu(fileName = "CuttingConfig", menuName = "Scriptable Objects/CuttingConfig")]
    public class CuttingConfig : ScriptableObject
    {
        public int PieceCount;
        public int Reward;
        public Sprite Overlay;
    }
}
