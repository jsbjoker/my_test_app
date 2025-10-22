using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Modules.Loggers;
using UnityEngine.Device;

namespace Modules.UI
{
    public class UIManager : IUIManager
    {
        private readonly IUIPresenterFactory _presenterFactory;
        private readonly ILogger _logger;

        private readonly Dictionary<Type, IUIWindowPresenter> _cachedPresenters = new();

        private CancellationToken GetLinked(CancellationToken token) =>
            CancellationTokenSource.CreateLinkedTokenSource(token, Application.exitCancellationToken).Token;

        public UIManager(IUIPresenterFactory presenterFactory, ILogger logger)
        {
            _presenterFactory = presenterFactory;
            _logger = logger;
        }

        public T Get<T>() where T : IUIWindowPresenter
        {
            if (!_cachedPresenters.ContainsKey(typeof(T))) throw new KeyNotFoundException($"Cannot get presenter: {typeof(T).Name}");
            return (T) _cachedPresenters[typeof(T)];
        }

        public async UniTask<T> ShowAsync<T>(CancellationToken token = default) where T : IUIWindowPresenter
        {
            try
            {
                var linkedToken = GetLinked(token);

                if (!_cachedPresenters.ContainsKey(typeof(T)))
                    _cachedPresenters[typeof(T)] = await _presenterFactory.CreateWindowPresenterAsync<T>();
            
                await _cachedPresenters[typeof(T)].ShowAsync(linkedToken);
                return Get<T>();
            }
            catch (OperationCanceledException)
            {
                //ignored
            }
            catch (Exception e)
            {
                _logger.LogException(e);
            }
            return default;
        }

        public async UniTask<T> ShowAsync<T, TModel>(TModel model, CancellationToken token = default) where T : IUIWindowPresenter
        {
            try
            {
                var linkedToken = GetLinked(token);

                if (!_cachedPresenters.ContainsKey(typeof(T)))
                    _cachedPresenters[typeof(T)] = await _presenterFactory.CreateWindowPresenterAsync<T>();
            
                await _cachedPresenters[typeof(T)].ShowAsync(model, linkedToken);
                return Get<T>();
            }
            catch (OperationCanceledException)
            {
                //ignored
            }
            catch (Exception e)
            {
                _logger.LogException(e);
            }
            return default;
        }

        public async UniTask HideAsync<T>(CancellationToken token = default) where T : IUIWindowPresenter
        {
            try
            {
                var linkedToken = GetLinked(token);
                if (!_cachedPresenters.ContainsKey(typeof(T))) return;
                await _cachedPresenters[typeof(T)].HideAsync(linkedToken);
            }
            catch (OperationCanceledException)
            {
                //ignored
            }
            catch (Exception e)
            {
                _logger.LogException(e);
            }
        }
    }
}