using System.Collections.Generic;
using UnityEngine;

namespace Modules.UI
{
    public class UIRootProvider : IRootProvider
    {
        private readonly IDictionary<ERoot, Transform> _roots;
        private readonly UIProjectContextRoot _projectContextRoot;

        public UIRootProvider(IDictionary<ERoot, Transform> roots, UIProjectContextRoot projectContextRoot)
        {
            _roots = roots;
            _projectContextRoot = projectContextRoot;
        }

        public Transform GetRoot(ERoot root)
        {
            return root == ERoot.ProjectContext ? _projectContextRoot.Root : _roots[root];
        }
    }
}