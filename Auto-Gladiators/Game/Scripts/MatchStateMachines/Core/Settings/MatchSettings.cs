using UnityEngine;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    [CreateAssetMenu(fileName = nameof(MatchSettings), menuName = "Settings/Game/Match/" + nameof(MatchSettings))]
    public class MatchSettings : ScriptableObject
    {
        [SerializeField] private float _bansDuration;
        [SerializeField] private float _selectHeroDuration;
        [SerializeField] private float _fightDuration;
        [SerializeField] private float _giveRewardsDuration;
        
        public float BansDuration => _bansDuration;
        public float SelectHeroDuration => _selectHeroDuration;
        public float FightDuration => _fightDuration;
        public float GiveRewardsDuration => _giveRewardsDuration;
    }
}