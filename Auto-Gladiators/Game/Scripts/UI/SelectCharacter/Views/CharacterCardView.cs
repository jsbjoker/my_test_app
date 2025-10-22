using System;
using Modules.UI;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Auto_Gladiators.Game.Scripts.UI.SelectCharacter
{
    public class CharacterCardView : UIView
    {
        [SerializeField] private Image _characterIcon;
        [SerializeField] private Button _characterButton;

        public IObservable<Unit> OnCharacterClick => _characterButton.OnClickAsObservable();
        
        public void SetIcon(Sprite sprite)
        {
            _characterIcon.sprite = sprite;
        }
    }
}