using Domain.SO;
using Infrastructure.DI;
using UnityEditor;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace DefaultNamespace.Application.UseCases
{
    public class BuildingProcessUseCase : IInitializable
    {
        [Inject] private IRepositoriesProvider _repositoriesProvider;
        
        private BuildingsRepository _buildingsRepository;
        private int _selectedObjectIndex;
        private GameObject _gridVisualization;

        public void Initialize()
        {
            _repositoriesProvider.TryGetRepository(out _buildingsRepository);
        }

        public void StartPlacement(int ID)
        {
            _selectedObjectIndex = _buildingsRepository.BuildingsConfigs.FindIndex(config => config.ID == ID);
            if (_selectedObjectIndex < 0)
                return;
            
            _gridVisualization.SetActive(true);
            
        }
    }
}