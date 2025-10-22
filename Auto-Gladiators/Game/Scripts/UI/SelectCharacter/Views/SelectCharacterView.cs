using System;
using Modules.UI;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Auto_Gladiators.Game.Scripts.UI.SelectCharacter
{
    public class SelectCharacterView : UIView
    {
        [SerializeField] private Button _applySelectCharacterButton;
        [SerializeField] private Transform _gridTransform;
        [SerializeField] private TextMeshProUGUI _timerText;
        [SerializeField] private Image _selected;

        public IObservable<Unit> OnApplySelectClicked => _applySelectCharacterButton.OnClickAsObservable();
        public Transform GridTransform => _gridTransform;

        public void SetTimer(string timer)
        {
            _timerText.text = timer;
        }

        public void SetSelectedIcon(Sprite sprite)
        {
            _selected.enabled = sprite;
            _selected.sprite = sprite;
        }
        
        public void SetButtonSelectButtonInteractable(bool state)
        {
            _applySelectCharacterButton.interactable = state;
        }
    }
}