using UnityEngine;

namespace Auto_Gladiators.Game.Scripts.Economies
{
    [CreateAssetMenu(fileName = nameof(EconomySettings), menuName = "Settings/Economy/EconomySettings", order = 0)]
    public class EconomySettings : ScriptableObject
    {
        [SerializeField] private int _initialBalance = 300;
        [SerializeField] private int _losePerHealthCompensation = 20;
        [SerializeField] private int _winCompensation;

        public int InitialBalance => _initialBalance;
        public int LosePerHealthCompensation => _losePerHealthCompensation;
        public int WinCompensation => _winCompensation;
    }
}