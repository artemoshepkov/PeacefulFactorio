using Domain.ValueObjects;
using UnityEngine;

namespace Domain.SO
{
    [CreateAssetMenu(fileName = "GridSettings", menuName = "Game/GameEntities/Grid")]
    public class GridSettingsRepository : RepositoryBase
    {
        public GridData GridData;
    }
}