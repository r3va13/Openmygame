using Elindery.Configs.Cutting;
using Elindery.Configs.Images;
using Elindery.UI.SelectCutting;
using Elindery.UI.SelectImage;
using UnityEngine;

namespace Elindery.Installers
{
    public class AppInstaller : MonoBehaviour
    {
        /// <summary>
        /// Все это делается с помощью ZenjectBinding реализуя интерфейс IInitializable.
        /// Но раз в ТЗ написано не использовать сторонние фреймворки, то сделаем это вручную.
        /// </summary>

        [SerializeField] ImagesConfig _imagesConfig;
        [SerializeField] CuttingConfigs _cuttingConfigs;
        
        [SerializeField] SelectImageScreen _selectImageScreen;
        [SerializeField] SelectCuttingScreen _selectCuttingScreen;
        
        void Start()
        {
            _selectImageScreen.Initialize(_imagesConfig, _selectCuttingScreen);
            _selectCuttingScreen.Initialize(_cuttingConfigs, _selectImageScreen);
        }
    }
}
