using UnityEngine;

namespace Auto_Gladiators.Game.Scripts.MatchHealths
{
    [CreateAssetMenu(fileName = nameof(MatchHealthSettings), menuName = "Settings/Game/Match/" + nameof(MatchHealthSettings), order = 0)]
    public class MatchHealthSettings : ScriptableObject
    {
        [SerializeField] private int _matchHealth;

        public int MatchHealth => _matchHealth;
    }
}