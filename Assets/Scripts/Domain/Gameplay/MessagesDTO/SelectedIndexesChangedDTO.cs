using UnityEngine;

namespace DefaultNamespace.Infrastructure.DTO
{
    public readonly struct SelectedIndexesChangedDTO
    {
        public readonly Vector3Int Indexes;

        public SelectedIndexesChangedDTO(Vector3Int indexes)
        {
            Indexes = indexes;
        }
    }
}