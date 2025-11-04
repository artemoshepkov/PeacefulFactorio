using System;
using DefaultNamespace.Infrastructure.DTO;
using Domain.SO;
using Infrastructure.DI;
using Infrastructure.UseCases;
using MessagePipe;
using UniRx;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Object = UnityEngine.Object;

namespace DefaultNamespace.Application.UseCases
{
    public class BuildingAddUseCase : IInitializable, IDisposable
    {
        [Inject] private readonly IRepositoriesProvider _repositoriesProvider;
        [Inject]private readonly Grid _grid;
        
        [Inject] private readonly ISubscriber<SelectedIndexesChangedDTO> _indexesChangedSubscriber;
        [Inject] private readonly ISubscriber<BoughtBuildingDTO> _boughtBuildingSubscriber;
        
        private CompositeDisposable _compositeDisposable;
        private Vector3Int _lastSelectedIndexes;
        
        private BuildingsRepository _buildingRepository;

        public void Initialize()
        {
            _repositoriesProvider.TryGetRepository(out _buildingRepository);
            
            _compositeDisposable = new()
            {
                _indexesChangedSubscriber.Subscribe(Handler),             
                _boughtBuildingSubscriber.Subscribe(Handler)
            };
        }
        
        public void Dispose()
        {
            _compositeDisposable?.Dispose();
            _compositeDisposable = null;
        }

        private void Handler(SelectedIndexesChangedDTO obj)
        {
            _lastSelectedIndexes = obj.Indexes;
        }

        private void Handler(BoughtBuildingDTO obj)
        {
            BuildingConfiguration buildingConfig = _buildingRepository.GetBuildingBy(obj.BuildingId);

            var addedBuilding = Object.Instantiate(buildingConfig.Prefab, Vector3.zero, Quaternion.identity);
            addedBuilding.transform.position = _grid.CellToWorld(_lastSelectedIndexes);
        }
    }
}