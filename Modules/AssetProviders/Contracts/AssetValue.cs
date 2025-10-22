using System;
using UnityEngine;

namespace Modules.AssetProviders
{
    [Serializable]
    public abstract class AssetValue<TValue, TCategory>
    {
        [SerializeField] private TValue _value;
        [SerializeField] private TCategory _category;

        public TValue Value => _value;
        public TCategory Category => _category;
    }
}