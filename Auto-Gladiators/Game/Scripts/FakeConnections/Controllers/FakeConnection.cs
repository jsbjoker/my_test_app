using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Modules.Networking;

namespace Auto_Gladiators.Game.Scripts.FakeConnections
{
    public class FakeConnection : IServerConnection
    {
        private readonly List<IAnswerMock> _mocks;
        
        public bool IsActive => false;
        public int ConnId => -1;

        public FakeConnection(List<IAnswerMock> mocks)
        {
            _mocks = mocks;
        }

        public UniTask SendAsync<TMessage>(TMessage message, CancellationToken token = default) where TMessage : struct, INetworkMessage
        {
            return UniTask.CompletedTask;
        }

        public UniTask<TResult> SendAsync<TMessage, TResult>(TMessage message, CancellationToken token = default) where TMessage : struct, INetworkMessage where TResult : INetworkMessage
        {
            return WaitMessage<TResult>(token);
        }

        public UniTask<TResult> WaitMessage<TResult>(CancellationToken token = default) where TResult : INetworkMessage
        {
            var mock = _mocks.FirstOrDefault(x => x.CanAnswer<TResult>());
            if (mock.GetAnswer() is TResult result)
            {
                return UniTask.FromResult(result);
            }
            return UniTask.FromException<TResult>(new ArgumentException("Cannot find mock for result: " + typeof(TResult).Name));
        }
    }
}