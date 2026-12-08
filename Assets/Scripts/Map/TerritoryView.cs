using System.Collections.Generic;
using UnityEngine;

namespace XMap.Map
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
    public sealed class TerritoryView : MonoBehaviour
    {
        public string Id { get; private set; }
        public string Title { get; private set; }
        public int Owner { get; private set; }
        private Mesh mesh;
        private MeshRenderer meshRenderer;
        private MaterialPropertyBlock propertyBlock;
        private static readonly Color[] OwnerColors =
        {
            new Color(0.10f, 0.31f, 0.55f),
            new Color(0.53f, 0.16f, 0.18f),
            new Color(0.20f, 0.39f, 0.31f),
            new Color(0.40f, 0.31f, 0.53f)
        };

        public void Initialize(string id, string title, int owner, IReadOnlyList<Vector2> polygon, Material material)
        {
            Id = id;
            Title = title;
            Owner = owner;
            mesh = new Mesh { name = "Territory " + id };
            var vertices = new Vector3[polygon.Count];
            for (int i = 0; i < polygon.Count; i++)
                vertices[i] = new Vector3(polygon[i].x, polygon[i].y, 0f);

            var triangles = new int[(polygon.Count - 2) * 3];
            for (int i = 0; i < polygon.Count - 2; i++)
            {
                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = i + 1;
                triangles[i * 3 + 2] = i + 2;
            }
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            GetComponent<MeshFilter>().sharedMesh = mesh;
            GetComponent<MeshCollider>().sharedMesh = mesh;
            meshRenderer = GetComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = material;
            propertyBlock = new MaterialPropertyBlock();
            ApplyOwnerColor();
            CreateBorder(polygon);
        }

        public void SetOwner(int owner)
        {
            Owner = Mathf.Abs(owner) % OwnerColors.Length;
            ApplyOwnerColor();
        }

        private void ApplyOwnerColor()
        {
            if (meshRenderer == null) return;
            meshRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor("_Color", OwnerColors[Mathf.Abs(Owner) % OwnerColors.Length]);
            meshRenderer.SetPropertyBlock(propertyBlock);
        }

        private void CreateBorder(IReadOnlyList<Vector2> polygon)
        {
            var borderObject = new GameObject("Border");
            borderObject.transform.SetParent(transform, false);
            var line = borderObject.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = polygon.Count;
            line.startWidth = 0.075f;
            line.endWidth = 0.075f;
            line.material = new Material(Shader.Find("Sprites/Default"));
            line.startColor = new Color(0.62f, 0.76f, 0.84f, 0.9f);
            line.endColor = line.startColor;
            for (int i = 0; i < polygon.Count; i++)
                line.SetPosition(i, new Vector3(polygon[i].x, polygon[i].y, -0.02f));
        }

        private void OnDestroy()
        {
            if (mesh != null) Destroy(mesh);
        }
    }
}