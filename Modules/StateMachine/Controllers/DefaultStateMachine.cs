using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Modules.StateMachine
{
    public abstract class DefaultStateMachine<TValue> : IStateMachine<TValue> where TValue : IState
    {
        private readonly Dictionary<Type, TValue> _states;
        private readonly ILogger _logger = Debug.unityLogger;

        private CancellationToken GetLinkedSource(CancellationToken token) =>
            CancellationTokenSource.CreateLinkedTokenSource(token, Application.exitCancellationToken).Token;
        public TValue CurrentState { get; private set; }
        
        protected DefaultStateMachine(IEnumerable<IInitializableState> states)
        {
            foreach (var state in states)
            {
                state.Initialize((IStateMachine<IState>) this);
            }
            _states = states.ToDictionary(x => x.GetType(), v =>(TValue) v);
        }
        
        public async UniTask EnterStateAsync<TKey>(CancellationToken token = default)
        {
            try
            {
                if (_states.TryGetValue(typeof(TKey), out TValue state))
                {
                    var linkedToken = GetLinkedSource(token);
                    if (linkedToken.IsCancellationRequested) return;
                    
                    if (CurrentState != null)
                    {
                        await CurrentState.ExitAsync(linkedToken);
                    }
                    
                    CurrentState = state;
                    _logger.Log(GetType().Name, $"Entering state: {CurrentState.GetType().Name}");
                    await CurrentState.EnterAsync(linkedToken);
                }
                else
                {
                    throw new KeyNotFoundException("Cannot find state: " + typeof(TKey).Name);
                }
            }
            catch (OperationCanceledException)
            {
                // ignored
            }
            catch (Exception e)
            {
                _logger.LogException(e);
            }
        }

        public async UniTask EnterStateAsync<TKey, TData>(TData data, CancellationToken token = default)
        {
            try
            {
                if (_states.TryGetValue(typeof(TKey), out TValue state))
                {
                    var linkedToken = GetLinkedSource(token);
                    if (linkedToken.IsCancellationRequested) return;
                    
                    if (CurrentState != null)
                        await CurrentState.ExitAsync(linkedToken);
                    
                    CurrentState = state;
                    _logger.Log(GetType().Name, $"Entering state: {CurrentState.GetType().Name}");
                    await CurrentState.EnterAsync(data, linkedToken);
                }
                else
                {
                    throw new KeyNotFoundException("Cannot find state: " + typeof(TKey).Name);
                }
            }
            catch (OperationCanceledException)
            {
                // ignored
            }
            catch (Exception e)
            {
                _logger.LogException(e);
            }
        }
    }
}