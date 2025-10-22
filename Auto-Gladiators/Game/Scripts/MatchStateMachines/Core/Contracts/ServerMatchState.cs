using System;
using System.Collections.Generic;
using System.Linq;
using Auto_Gladiators.Game.Scripts.Players;
using Cysharp.Threading.Tasks;
using UniRx;

namespace Auto_Gladiators.Game.Scripts.MatchStateMachines
{
    public abstract class ServerMatchState : MatchState
    {
        protected readonly IServerPlayerStorage PlayersStorage;

        protected bool AllReady => PlayersStorage.Items.Values.All(x => x.GetEntity<IMatchStateEntity>().State.Value == State);
        
        protected IObservable<DictionaryAddEvent<string, IPlayer>> OnAdd => PlayersStorage.Items.ObserveAdd();
        protected IObservable<DictionaryRemoveEvent<string, IPlayer>> OnRemove => PlayersStorage.Items.ObserveRemove();

        protected ServerMatchState(IServerPlayerStorage playersStorage)
        {
            PlayersStorage = playersStorage;
        }

        protected async UniTask SyncAll<T>(T message) where T : struct, IMatchStateMessage =>
            await UniTask.WhenAll(PlayersStorage.Items.Values.Select(x => x.GetEntity<IMatchStateEntity>().SyncMatchState(message)));

        protected async UniTask Sync<T>(IPlayer player, T message) where T : struct, IMatchStateMessage =>
            await player.GetEntity<IMatchStateEntity>().SyncMatchState(message);
    }
}