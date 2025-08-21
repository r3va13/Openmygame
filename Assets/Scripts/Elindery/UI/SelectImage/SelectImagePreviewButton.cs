using System;
using Elindery.Configs.Images;
using UnityEngine;
using UnityEngine.UI;

namespace Elindery.UI.SelectImage
{
    public class SelectImagePreviewButton : MonoBehaviour
    {
        [SerializeField] Image _image;
        [SerializeField] Button _button;
        
        ImageConfig _imageConfig;
        Action<ImageConfig> _onImageSelected;

        public void Initialize(ImageConfig imageConfig, Action<ImageConfig> onImageSelected)
        {
            _imageConfig = imageConfig;
            _onImageSelected = onImageSelected;
            _image.sprite = _imageConfig.Sprite;
            _button.onClick.AddListener(OnButtonClicked);
        }

        void OnButtonClicked()
        {
            _onImageSelected.Invoke(_imageConfig);
        }
    }
}
