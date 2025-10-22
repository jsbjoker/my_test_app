using UnityEngine;

namespace Modules.UI
{
    public interface IRootProvider
    {
        Transform GetRoot(ERoot root);
    }
}