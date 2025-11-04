namespace Infrastructure.UseCases
{
    public readonly struct BoughtBuildingDTO
    {
        public readonly int BuildingId;

        public BoughtBuildingDTO(int buildingId)
        {
            BuildingId = buildingId;
        }
    }
}