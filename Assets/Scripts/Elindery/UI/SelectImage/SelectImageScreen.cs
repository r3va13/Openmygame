using System.Collections.Generic;
using Elindery.Configs.Images;
using Elindery.UI.SelectCutting;
using UnityEngine;

namespace Elindery.UI.SelectImage
{
    public class SelectImageScreen : MonoBehaviour
    {
        SelectCuttingScreen _selectCuttingScreen;
        ImagesConfig _imagesConfig;

        [SerializeField] SelectImagePreviewButton _selectImagePreviewButton;

        readonly HashSet<SelectImagePreviewButton> _createdButtons = new();

        public void Initialize(ImagesConfig imagesConfig, SelectCuttingScreen selectCuttingScreen)
        {
            _imagesConfig = imagesConfig;
            _selectCuttingScreen = selectCuttingScreen;

            foreach (ImageConfig config in _imagesConfig.Data)
            {
                SelectImagePreviewButton button = Instantiate(_selectImagePreviewButton, transform);
                button.Initialize(config, OnImageSelected);
                _createdButtons.Add(button);
            }

            Show();
        }

        void OnImageSelected(ImageConfig imageConfig)
        {
            _selectCuttingScreen.Show(imageConfig);
            Hide();
        }

        public void Show()
        {
            gameObject.SetActive(true);
        }

        void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
