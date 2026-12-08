using UnityEngine;

namespace XMap.Map
{
    [RequireComponent(typeof(Camera))]
    public sealed class MapCameraController : MonoBehaviour
    {
        [SerializeField] private float dragSensitivity = 0.01f;
        [SerializeField] private float zoomSensitivity = 0.01f;
        [SerializeField] private float minZoom = 2f;
        [SerializeField] private float maxZoom = 18f;
        [SerializeField] private Vector2 worldMin = new Vector2(-30f, -20f);
        [SerializeField] private Vector2 worldMax = new Vector2(30f, 20f);

        private Camera mapCamera;
        private Vector2 previousTouchPosition;
        private float previousPinchDistance;
        private bool dragging;

        private void Awake() => mapCamera = GetComponent<Camera>();

        private void Update()
        {
            if (Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                {
                    previousTouchPosition = touch.position;
                    dragging = true;
                }
                else if (touch.phase == TouchPhase.Moved && dragging)
                {
                    Vector3 before = mapCamera.ScreenToWorldPoint(previousTouchPosition);
                    Vector3 after = mapCamera.ScreenToWorldPoint(touch.position);
                    transform.position += before - after;
                    previousTouchPosition = touch.position;
                    ClampPosition();
                }
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                    dragging = false;
            }
            else if (Input.touchCount >= 2)
            {
                dragging = false;
                Touch a = Input.GetTouch(0);
                Touch b = Input.GetTouch(1);
                float distance = Vector2.Distance(a.position, b.position);
                if (previousPinchDistance > 0f)
                    Zoom((previousPinchDistance - distance) * zoomSensitivity);
                previousPinchDistance = distance;
            }
            else
            {
                previousPinchDistance = 0f;
                dragging = false;
            }

#if UNITY_EDITOR
            float wheel = Input.mouseScrollDelta.y;
            if (Mathf.Abs(wheel) > 0.001f) Zoom(-wheel * 0.5f);
            if (Input.GetMouseButtonDown(0)) previousTouchPosition = Input.mousePosition;
            if (Input.GetMouseButton(0))
            {
                Vector2 current = Input.mousePosition;
                Vector3 before = mapCamera.ScreenToWorldPoint(previousTouchPosition);
                Vector3 after = mapCamera.ScreenToWorldPoint(current);
                transform.position += before - after;
                previousTouchPosition = current;
                ClampPosition();
            }
#endif
        }

        private void Zoom(float amount)
        {
            mapCamera.orthographicSize = Mathf.Clamp(mapCamera.orthographicSize + amount, minZoom, maxZoom);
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
