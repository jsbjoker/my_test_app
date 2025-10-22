using System;
using AYellowpaper.SerializedCollections;
using Modules.AssetProviders;
using UnityEngine;

namespace Auto_Gladiators.Game.Scripts.Cards
{
    [Serializable]
    public class CardInfo
    {
        [SerializeField] private int _maxLevel = 5;
        [SerializeField] private ECardRarity _rarity = ECardRarity.Common;
        [SerializeField] private int _cost = 100;
        [SerializeField] private ESpriteKey _icon;
        [SerializeField] private SerializedDictionary<int, SerializedDictionary<string, float>> _params;

        public int MaxLevel => _maxLevel;
        public ECardRarity Rarity => _rarity;
        public int Cost => _cost;
        public ESpriteKey Icon => _icon;
        public SerializedDictionary<int, SerializedDictionary<string, float>> Params => _params;
    }
}