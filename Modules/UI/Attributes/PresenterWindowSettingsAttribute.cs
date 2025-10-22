using System;
using Modules.AssetProviders;

namespace Modules.UI
{
    [AttributeUsage(AttributeTargets.Class)]
    public class PresenterWindowSettingsAttribute : Attribute
    {
        public EAssetKey AssetKey { get; }
        public ERoot Root { get; }

        public PresenterWindowSettingsAttribute(EAssetKey assetKey, ERoot root)
        {
            AssetKey = assetKey;
            Root = root;
        }
    }
}