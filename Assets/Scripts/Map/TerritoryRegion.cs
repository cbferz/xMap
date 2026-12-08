using System;
using System.Collections.Generic;
using UnityEngine;

namespace XMap.Map
{
    [Serializable]
    public sealed class TerritoryRegion
    {
        public string id;
        public string displayName;
        public int ownerIndex;
        public List<Vector2> boundary = new List<Vector2>();
    }
}
