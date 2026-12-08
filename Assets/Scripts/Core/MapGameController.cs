using System.Collections.Generic;
using UnityEngine;
using XMap.Map;

namespace XMap.Core
{
    public sealed class MapGameController : MonoBehaviour
    {
        [SerializeField] private Camera mapCamera;
        [SerializeField] private Material territoryMaterial;
        private readonly List<TerritoryView> territories = new List<TerritoryView>();
        private TerritoryView selected;
        private int activeFaction = 0;
        private bool editorMode;
        private bool threeDimensional;

        public IReadOnlyList<TerritoryView> Territories => territories;
        public TerritoryView Selected => selected;
        public int ActiveFaction => activeFaction;
        public bool EditorMode => editorMode;
        public bool ThreeDimensional => threeDimensional;
        public string Status { get; private set; } = "Мир готов";

        private void Start()
        {
            if (mapCamera == null) mapCamera = Camera.main;
            if (territoryMaterial == null)
            {
                var shader = Shader.Find("Unlit/Color");
                if (shader == null) shader = Shader.Find("Sprites/Default");
                territoryMaterial = new Material(shader);
            }
            CreateInitialWorld();
            LoadIfAvailable();
        }

        private void Update()
        {
            if (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Ended)
                SelectAt(Input.GetTouch(0).position);
#if UNITY_EDITOR
            if (Input.GetMouseButtonUp(0)) SelectAt(Input.mousePosition);
#endif
        }

        private void CreateInitialWorld()
        {
            AddRegion("north", "Северный край", 0, new[]
            {
                new Vector2(-17, 8), new Vector2(-12, 14), new Vector2(-3, 15),
                new Vector2(1, 10), new Vector2(-3, 4), new Vector2(-12, 3)
            });
            AddRegion("coast", "Прибрежье", 1, new[]
            {
                new Vector2(1, 10), new Vector2(8, 13), new Vector2(16, 8),
                new Vector2(14, 2), new Vector2(6, 1), new Vector2(-3, 4)
            });
            AddRegion("west", "Западные земли", 0, new[]
            {
                new Vector2(-17, 8), new Vector2(-12, 3), new Vector2(-3, 4),
                new Vector2(-5, -4), new Vector2(-13, -7), new Vector2(-18, -2)
            });
            AddRegion("central", "Центральная область", 1, new[]
            {
                new Vector2(-3, 4), new Vector2(6, 1), new Vector2(8, -6),
                new Vector2(1, -12), new Vector2(-7, -9), new Vector2(-5, -4)
            });
            AddRegion("east", "Восточный рубеж", 2, new[]
            {
                new Vector2(14, 2), new Vector2(16, 8), new Vector2(20, 4),
                new Vector2(19, -6), new Vector2(8, -6)
            });
            AddRegion("south", "Южная долина", 2, new[]
            {
                new Vector2(-13, -7), new Vector2(-7, -9), new Vector2(1, -12),
                new Vector2(8, -6), new Vector2(19, -6), new Vector2(12, -14), new Vector2(-8, -16)
            });
        }

        private void AddRegion(string id, string title, int owner, IReadOnlyList<Vector2> points)
        {
            var go = new GameObject(title);
            var view = go.AddComponent<TerritoryView>();
            view.Initialize(id, title, owner, points, territoryMaterial);
            territories.Add(view);
        }

        public void SelectAt(Vector2 screenPosition)
        {
            if (mapCamera == null) return;
            Ray ray = mapCamera.ScreenPointToRay(screenPosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 200f))
            {
                var region = hit.collider.GetComponent<TerritoryView>();
                if (region != null)
                {
                    selected = region;
                    Status = "Выбрано: " + region.Title;
                }
            }
        }

        public void CaptureSelected()
        {
            if (selected == null) { Status = "Сначала выберите область"; return; }
            selected.SetOwner(activeFaction);
            Status = selected.Title + " перешла под ваш контроль";
            Save();
        }

        public void CycleFaction()
        {
            activeFaction = (activeFaction + 1) % 3;
            Status = "Активная сторона: " + (activeFaction + 1);
        }

        public void ToggleEditor()
        {
            editorMode = !editorMode;
            Status = editorMode ? "Режим редактора включён" : "Режим игры";
        }

        public void Toggle3D()
        {
            threeDimensional = !threeDimensional;
            if (mapCamera != null)
            {
                mapCamera.orthographic = !threeDimensional;
                mapCamera.fieldOfView = 48f;
                mapCamera.transform.rotation = threeDimensional ? Quaternion.Euler(12f, 0f, 0f) : Quaternion.identity;
            }
            Status = threeDimensional ? "Объёмный обзор" : "Плоская карта";
        }

        public void Save()
        {
            var data = new MapSaveData { mapName = "Архипелаг" };
            foreach (var region in territories)
            {
                var item = new RegionSaveData { id = region.Id, title = region.Title, owner = region.Owner };
                data.regions.Add(item);
            }
            LocalSaveSystem.Save(data);
            Status = "Мир сохранён на устройстве";
        }

        private void LoadIfAvailable()
        {
            var data = LocalSaveSystem.Load();
            if (data == null || data.regions == null) return;
            foreach (var item in data.regions)
            {
                var region = territories.Find(x => x.Id == item.id);
                if (region != null) region.SetOwner(item.owner);
            }
            Status = "Локальное сохранение загружено";
        }
    }
}
