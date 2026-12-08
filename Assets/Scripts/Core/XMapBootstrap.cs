using UnityEngine;

namespace XMap.Core
{
    public sealed class XMapBootstrap : MonoBehaviour
    {
        [SerializeField] private Camera mapCamera;

        private void Awake()
        {
            if (mapCamera == null) mapCamera = Camera.main;
            if (mapCamera == null)
                Debug.LogWarning("xMap: назначьте камеру карты в сцене.");
        }
    }
}
