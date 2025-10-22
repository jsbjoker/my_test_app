namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public enum EMatchState
    {
        None = 0,
        WaitPlayers = 1,
        Bans = 5,
        SelectCharacter = 10,
        BeforeStartInit = 12,
        SelectCards = 15,
        Fight = 20,
        CheckResult = 25,
        GiveRewards = 30
    }
}