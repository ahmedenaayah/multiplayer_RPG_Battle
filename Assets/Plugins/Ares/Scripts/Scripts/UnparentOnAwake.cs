using UnityEngine;

namespace Ares.Examples
{
    public class UnparentOnAwake : MonoBehaviour
    {
        private void Awake()
        {
            transform.SetParent(null, true);
        }
    }
}
