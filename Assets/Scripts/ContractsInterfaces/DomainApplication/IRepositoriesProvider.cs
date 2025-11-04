using Domain.SO;

namespace Infrastructure.DI
{
    public interface IRepositoriesProvider
    {
        bool TryGetRepository<T>(out T repository) where T : RepositoryBase, new();
    }
}