namespace DefaultNamespace.Infrastructure.DTO
{
    public class AddResourcesRequestDTO
    {
        public AddResourcesRequestDTO(int amountToAdd)
        {
            AmountToAdd = amountToAdd;
        }

        public int AmountToAdd;
    }
    
    public class SpendResourcesRequestDTO
    {
        public SpendResourcesRequestDTO(int amountToSpend)
        {
            AmountToSpend = amountToSpend;
        }

        public int AmountToSpend;
    }
}