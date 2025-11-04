namespace Infrastructure.UseCases
{
    public readonly struct NotEnoughResourceToBuyDTO
    {
        public readonly int MissingAmount;

        public NotEnoughResourceToBuyDTO(int missingAmount)
        {
            MissingAmount = missingAmount;
        }
    }
}