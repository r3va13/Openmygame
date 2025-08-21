using System;
using Elindery.Configs.Cutting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Elindery.UI.SelectCutting
{
    public class SelectCuttingButton : MonoBehaviour
    {
        [SerializeField] GameObject _onState;
        [SerializeField] GameObject _offState;
        [SerializeField] TMP_Text[] _texts;
        [SerializeField] Button _button;

        CuttingConfig _config;
        Action<CuttingConfig> _onCuttingConfigSelected;
        
        public void Initialize(CuttingConfig config, Action<CuttingConfig> onCuttingConfigSelected)
        {
            _config = config;
            _onCuttingConfigSelected = onCuttingConfigSelected;
            
            foreach (TMP_Text text in _texts) text.text = _config.PieceCount.ToString();
            
            _button.onClick.AddListener(OnButtonClicked);
        }

        void OnButtonClicked()
        {
            _onCuttingConfigSelected?.Invoke(_config);
        }

        public void SetSelected(CuttingConfig cuttingConfig)
        {
            bool isSelected = _config == cuttingConfig;
            
            _onState.SetActive(isSelected);
            _offState.SetActive(!isSelected);
        }
    }
}
