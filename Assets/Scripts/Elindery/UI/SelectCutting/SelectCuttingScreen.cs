using System.Collections.Generic;
using Elindery.Configs.Cutting;
using Elindery.Configs.Images;
using Elindery.UI.SelectImage;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Elindery.UI.SelectCutting
{
    public class SelectCuttingScreen : MonoBehaviour
    {
        CuttingConfigs _cuttingConfigs;
        SelectImageScreen _selectImageScreen;
        
        [SerializeField] Image _mainImage;
        [SerializeField] Image _overlayImage;
        [SerializeField] Button _backButton;
        [SerializeField] TMP_Text _rewardText;
        [SerializeField] Transform _cuttingButtonsContainer;
        [SerializeField] SelectCuttingButton _cuttingButtonPrefab;
        [SerializeField] Button _startFreeButton;
        [SerializeField] Button _startADButton;
        [SerializeField] Button _startGoldButton;
        [SerializeField] TMP_Text _startGoldText;

        readonly HashSet<SelectCuttingButton> _createdButtons = new();

        ImageConfig _imageConfig;
        CuttingConfig _cuttingConfig;
        
        public void Initialize(CuttingConfigs cuttingConfigs, SelectImageScreen selectImageScreen)
        {
            _cuttingConfigs = cuttingConfigs;
            _selectImageScreen = selectImageScreen;
            
            foreach (CuttingConfig config in _cuttingConfigs.Data)
            {
                SelectCuttingButton button = Instantiate(_cuttingButtonPrefab, _cuttingButtonsContainer);
                button.Initialize(config, OnCuttingConfigSelected);
                _createdButtons.Add(button);
            }
            
            _backButton.onClick.AddListener(OnBackButtonClicked);
            _startFreeButton.onClick.AddListener(OnFreeButtonClicked);
            _startADButton.onClick.AddListener(OnAdButtonClicked);
            _startGoldButton.onClick.AddListener(OnGoldButtonClicked);
            Hide();
        }

        public void Show(ImageConfig imageConfig)
        {
            _imageConfig = imageConfig;
            _mainImage.sprite = _imageConfig.Sprite;
            OnCuttingConfigSelected(_cuttingConfigs.Data[0]);
            _startADButton.gameObject.SetActive(_imageConfig.CostTypesType == ImageConfig.CostTypes.Ad);
            _startFreeButton.gameObject.SetActive(_imageConfig.CostTypesType == ImageConfig.CostTypes.Free);
            _startGoldButton.gameObject.SetActive(_imageConfig.CostTypesType == ImageConfig.CostTypes.Gold);
            _startGoldText.text = $"Start ({_imageConfig.Cost})";
            gameObject.SetActive(true);
        }
        
        void OnCuttingConfigSelected(CuttingConfig cuttingConfig)
        {
            _cuttingConfig = cuttingConfig;
            _overlayImage.sprite = _cuttingConfig.Overlay;
            _rewardText.text = $"Reward: {_cuttingConfig.Reward}";
            
            foreach (SelectCuttingButton button in _createdButtons) button.SetSelected(_cuttingConfig);
        }

        void OnBackButtonClicked()
        {
            Hide();
            _selectImageScreen.Show();
        }

        void OnFreeButtonClicked()
        {
            OnVerifiedStart();
        }

        void OnGoldButtonClicked()
        {
            // if (ResourcesHandler.Gold.TrySpend(_imageConfig.Cost))
            // {
            //     OnVerifiedStart();
            // }
        }

        void OnAdButtonClicked()
        {
            // AdsManager.ShowAd(() =>
            // {
            //     OnVerifiedStart();
            // });
        }

        void Hide()
        {
            gameObject.SetActive(false);
        }

        void OnVerifiedStart()
        {
            Debug.Log($"Starting with {_imageConfig.name} and {_cuttingConfig.name}");
        }
    }
}
