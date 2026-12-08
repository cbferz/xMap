using System;
using System.Collections.Generic;
using UnityEngine;

namespace XMap.Core
{
    [Serializable]
    public sealed class MapSaveData
    {
        public string mapName = "Новая карта";
        public List<RegionSaveData> regions = new List<RegionSaveData>();
    }

    [Serializable]
    public sealed class RegionSaveData
    {
        public string id;
        public string title;
        public int owner;
        public List<Vector2> points = new List<Vector2>();
    }
}
