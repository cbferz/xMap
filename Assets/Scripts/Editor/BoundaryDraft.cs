using System.Collections.Generic;
using UnityEngine;

namespace XMap.Editor
{
    public sealed class BoundaryDraft : MonoBehaviour
    {
        [SerializeField] private Camera mapCamera;
        [SerializeField] private LineRenderer previewLine;
        [SerializeField] private float minimumPointDistance = 0.15f;

        private readonly List<Vector2> points = new List<Vector2>();
        public IReadOnlyList<Vector2> Points => points;

        private void Awake()
        {
            if (mapCamera == null) mapCamera = Camera.main;
            if (previewLine != null) previewLine.positionCount = 0;
        }

        public void Begin(Vector2 screenPosition)
        {
            points.Clear();
            AddPoint(screenPosition);
            RefreshPreview();
        }

        public void Continue(Vector2 screenPosition)
        {
            if (points.Count == 0) return;
            Vector3 world = mapCamera.ScreenToWorldPoint(
                new Vector3(screenPosition.x, screenPosition.y, -mapCamera.transform.position.z));
            if (Vector2.Distance(points[points.Count - 1], world) >= minimumPointDistance)
            {
                points.Add(world);
                RefreshPreview();
            }
        }

        public List<Vector2> Finish()
        {
            var result = new List<Vector2>(points);
            points.Clear();
            if (previewLine != null) previewLine.positionCount = 0;
            return result;
        }

        private void AddPoint(Vector2 screenPosition)
        {
            if (mapCamera == null) return;
            Vector3 world = mapCamera.ScreenToWorldPoint(
                new Vector3(screenPosition.x, screenPosition.y, -mapCamera.transform.position.z));
            points.Add(world);
        }

        private void RefreshPreview()
        {
            if (previewLine == null) return;
            previewLine.positionCount = points.Count;
            for (int i = 0; i < points.Count; i++)
                previewLine.SetPosition(i, new Vector3(points[i].x, points[i].y, 0f));
        }
    }
}
