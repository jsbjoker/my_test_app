using UnityEngine;

namespace Modules.UI
{
    public class UIProjectContextRoot : MonoBehaviour
    {
        [SerializeField] private Transform _root;

        public Transform Root => _root;
    }
}