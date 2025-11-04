using System;
using System.Collections.Generic;
using UnityEngine;

namespace Domain.SO
{
    [CreateAssetMenu(fileName = "Buildings", menuName = "Game/Buildings")]
    public class BuildingsRepository : RepositoryBase
    {
        public List<BuildingConfiguration> BuildingsConfigs = new();

        public BuildingConfiguration GetBuildingBy(int ID) =>
            BuildingsConfigs
                .Find(config => config.ID == ID);
    }

    [Serializable]
    public class BuildingConfiguration
    {
        [field: SerializeField] public int ID { get; private set; }
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public Vector2Int Size { get; private set; } = Vector2Int.one;
        [field: SerializeField] public int Price { get; private set; } = 0;
        [field: SerializeField] public GameObject Prefab { get; private set; }
    }
}