using System.Collections.Generic;
using Auto_Gladiators.Game.Scripts.Characters;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace Auto_Gladiators.Game.Scripts.Stats
{
    [CreateAssetMenu(fileName = nameof(StatRoster), menuName = "Settings/Game/Stats/" + nameof(StatRoster), order = 0)]
    public class StatRoster : ScriptableObject
    {
        [SerializeField] private SerializedDictionary<ECharacter, SerializedDictionary<EStat, float>> _stats;

        public IReadOnlyDictionary<ECharacter, SerializedDictionary<EStat, float>> Stats => _stats;
    }
}