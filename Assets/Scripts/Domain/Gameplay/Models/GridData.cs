using System;
using UnityEngine;

namespace Domain.ValueObjects
{
    [Serializable]
    public class GridData
    {
        public Vector2Int GridSize;
        public Vector2 CellSize;
    }
}