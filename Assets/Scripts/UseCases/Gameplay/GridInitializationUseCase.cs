using Domain.SO;
using Infrastructure.DI;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Infrastructure.UseCases
{
    public class GridInitializationUseCase : IInitializable
    {
        [Inject] private readonly IRepositoriesProvider _repositoriesProvider;
        
        public void Initialize()
        {
            _repositoriesProvider.TryGetRepository<GridSettingsRepository>(out var repos);
            
            
        }
    }
    
    
}