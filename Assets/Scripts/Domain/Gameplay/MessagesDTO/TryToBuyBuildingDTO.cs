namespace Infrastructure.UseCases
{
    public readonly struct TryToBuyBuildingDTO
    {
        public readonly int BuildingId;
        public readonly int Price;

        public TryToBuyBuildingDTO(int buildingId, int price)
        {
            BuildingId = buildingId;
            Price = price;
        }
    }
}