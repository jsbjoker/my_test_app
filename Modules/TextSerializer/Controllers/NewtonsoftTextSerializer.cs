using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

namespace Modules.TextSerializer
{
    public class NewtonsoftTextSerializer : ITextSerializer
    {
        private readonly ILogger _logger = Debug.unityLogger;
        
        public UniTask<string> SerializeAsync(object obj, CancellationToken token = default)
        {
            try
            {
                var json = JsonConvert.SerializeObject(obj);
                return UniTask.FromResult(json);
            }
            catch (Exception e)
            {
                _logger.LogError(GetType().Name, e.Message);
                throw;
            }
        }

        public UniTask<T> DeserializeAsync<T>(string json, CancellationToken token = default)
        {
            try
            {
                var obj = JsonConvert.DeserializeObject<T>(json);
                return UniTask.FromResult(obj);
            }
            catch (Exception e)
            {
                _logger.LogError(GetType().Name, e.Message);
                throw;
            }
        }
    }
}