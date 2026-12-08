using UnityEngine;

namespace XMap.Map
{
    [RequireComponent(typeof(Camera))]
    public sealed class MapCameraController : MonoBehaviour
    {
        [SerializeField] private float panSpeed = 1f;
        [SerializeField] private float zoomSpeed = 0.012f;
        [SerializeField] private float minZoom = 7f;
        [SerializeField] private float maxZoom = 28f;
        [SerializeField] private Vector2 worldMin = new Vector2(-22f, -18f);
        [SerializeField] private Vector2 worldMax = new Vector2(22f, 18f);
        private Camera mapCamera;
        private Vector2 lastTouch;
        private float lastPinchDistance;
        private bool isDragging;

        private void Awake() => mapCamera = GetComponent<Camera>();

        private void Update()
        {
            if (Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                {
                    lastTouch = touch.position;
                    isDragging = true;
                }
                else if (touch.phase == TouchPhase.Moved && isDragging)
                {
                    Pan(lastTouch, touch.position);
                    lastTouch = touch.position;
                }
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                    isDragging = false;
                lastPinchDistance = 0f;
            }
            else if (Input.touchCount >= 2)
            {
                isDragging = false;
                Touch a = Input.GetTouch(0);
                Touch b = Input.GetTouch(1);
                float distance = Vector2.Distance(a.position, b.position);
                if (lastPinchDistance > 0f)
                    Zoom((lastPinchDistance - distance) * zoomSpeed);
                lastPinchDistance = distance;
            }
            else
            {
                isDragging = false;
                lastPinchDistance = 0f;
            }

#if UNITY_EDITOR
            if (Input.GetMouseButtonDown(0)) lastTouch = Input.mousePosition;
            if (Input.GetMouseButton(0))
            {
                Vector2 current = Input.mousePosition;
                Pan(lastTouch, current);
                lastTouch = current;
            }
            float wheel = Input.mouseScrollDelta.y;
            if (Mathf.Abs(wheel) > 0.001f) Zoom(-wheel * 0.8f);
#endif
        }

        private void Pan(Vector2 from, Vector2 to)
        {
            if (!TryMapPoint(from, out Vector3 a) || !TryMapPoint(to, out Vector3 b)) return;
            Vector3 delta = a - b;
            transform.position += delta * panSpeed;
            ClampPosition();
        }

        private bool TryMapPoint(Vector2 screen, out Vector3 point)
        {
            Ray ray = mapCamera.ScreenPointToRay(screen);
            Plane plane = new Plane(Vector3.forward, Vector3.zero);
            if (plane.Raycast(ray, out float distance))
            {
                point = ray.GetPoint(distance);
                return true;
            }
            point = Vector3.zero;
            return false;
        }

        private void Zoom(float amount)
        {
            if (mapCamera.orthographic)
                mapCamera.orthographicSize = Mathf.Clamp(mapCamera.orthographicSize + amount, minZoom, maxZoom);
            else
                mapCamera.fieldOfView = Mathf.Clamp(mapCamera.fieldOfView + amount * 0.5f, 30f, 75f);
            ClampPosition();
        }

        private void ClampPosition()
        {
            Vector3 p = transform.position;
            p.x = Mathf.Clamp(p.x, worldMin.x, worldMax.x);
            p.y = Mathf.Clamp(p.y, worldMin.y, worldMax.y);
            transform.position = p;
        }
    }
}