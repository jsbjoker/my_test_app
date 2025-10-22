using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace Modules.Mediators.Initialize
{
    public class InitializeMediator : IInitializable, IDisposable
    {
        private readonly CancellationTokenSource _cancellationToken = new();
        private readonly ILogger _logger = Debug.unityLogger;
        private List<IInitializeListener> _initializeListeners;
        private List<IOrderInitializeListener> _orderInitializeListeners;
        
        public InitializeMediator(List<IInitializeListener> initializeListeners, List<IOrderInitializeListener> orderInitializeListener)
        {
            _initializeListeners = initializeListeners;
            _orderInitializeListeners = orderInitializeListener;
        }

        public async void Initialize()
        {
            try
            {
                var orderedGroups = _orderInitializeListeners.GroupBy(x => x.Order).OrderBy(x => x.Key);
                foreach (var initializeGroup in orderedGroups)
                {
                    await UniTask.WhenAll(initializeGroup.Select(x => x.InitializeAsync(_cancellationToken.Token)));
                }
                await UniTask.WhenAll(_initializeListeners.Select(x => x.InitializeAsync(_cancellationToken.Token)));
            }
            catch (OperationCanceledException)
            {
                //ignored
            }
            catch (Exception e)
            {
                _logger.LogError(nameof(InitializeMediator), e.Message);
            }
            finally
            {
                _initializeListeners.Clear();
                _orderInitializeListeners.Clear();
                _initializeListeners = null;
                _orderInitializeListeners = null;
            }
        }

        public void Dispose()
        {
            _cancellationToken?.Cancel();
        }
    }
}