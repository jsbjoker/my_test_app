using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace Auto_Gladiators.Game.Scripts.Cards.Settings
{
    [CreateAssetMenu(fileName = nameof(CardsSettings), menuName = "Settings/Game/Cards/" + nameof(CardsSettings), order = 0)]
    public class CardsSettings : ScriptableObject
    {
        [SerializeField] private SerializedDictionary<ECard, int> _cardsMaxLevels;

        public IReadOnlyDictionary<ECard, int> CardsMaxLevels => _cardsMaxLevels;
    }
}