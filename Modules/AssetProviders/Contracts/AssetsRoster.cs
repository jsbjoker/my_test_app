using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace Modules.AssetProviders
{
    public abstract class AssetsRoster<TAssetValue, TSpriteValue> : ScriptableObject
    {
        [SerializeField] private List<EAssetKey> _assetsPreload = new();
        [SerializeField] private List<EAssetCategory> _assetsCategoryPreload = new();
        [SerializeField] private SerializedDictionary<EAssetKey, TAssetValue> _assets;
        
        [SerializeField] private List<ESpriteKey> _spritePreload = new();
        [SerializeField] private List<ESpriteCategory> _spriteCategoryPreload = new();
        [SerializeField] private SerializedDictionary<ESpriteKey, TSpriteValue> _sprites;

        public IReadOnlyList<EAssetKey> AssetsPreload => _assetsPreload;
        public List<EAssetCategory> AssetsCategoryPreload => _assetsCategoryPreload;
        public IReadOnlyDictionary<EAssetKey, TAssetValue> Assets => _assets;
        public List<ESpriteKey> SpritePreload => _spritePreload;
        public List<ESpriteCategory> SpriteCategoryPreload => _spriteCategoryPreload;
        public IReadOnlyDictionary<ESpriteKey, TSpriteValue> Sprites => _sprites;
    }
}