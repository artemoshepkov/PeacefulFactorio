using System.Linq;
using _Project.Scripts.Whisper_of_tea.Presentation.Views;
using DefaultNamespace.Infrastructure.DTO;
using Domain.SO;
using Infrastructure.DI;
using Infrastructure.UseCases;
using MessagePipe;
using UniRx;
using UnityEngine;
using VContainer;
using SpendResourcesRequestDTO = DefaultNamespace.Infrastructure.DTO.SpendResourcesRequestDTO;

namespace _Project.Scripts.Whisper_of_tea.Presentation.Presenters
{
    public class ResourcesPresenter : LayoutPresenterBase<ResourcesView>
    {
        [Inject] private readonly IRepositoriesProvider _repositoriesProvider;
        
        [Inject] private readonly IPublisher<AddResourcesRequestDTO> _publisherAdd;
        [Inject] private readonly IPublisher<TryToBuyBuildingDTO> _publisherTryToBuy;
        [Inject] private readonly ISubscriber<ResourcesUpdatedDTO> _subscriber;
        
        private BuildingsRepository _buildingsRepository;

        private CompositeDisposable _compositeDisposable = new();

        public override void Initialize()
        {
            _repositoriesProvider.TryGetRepository(out _buildingsRepository);
            
            layoutView.OnIncreaseResourcesButtonClicked
                .Subscribe(_ =>
                {
                    _publisherAdd.Publish(new AddResourcesRequestDTO(3));
                })
                .AddTo(_compositeDisposable);

            layoutView.OnSpendResourcesButtonClicked
                .Subscribe(_ =>
                {
                    BuildingConfiguration buildingConfig = _buildingsRepository.BuildingsConfigs.First();
                    _publisherTryToBuy.Publish(new TryToBuyBuildingDTO(buildingConfig.ID, buildingConfig.Price));
                })
                .AddTo(_compositeDisposable);
            
            _subscriber
                .Subscribe(dto => layoutView.UpdateLabel(dto.Resources.Amount))
                .AddTo(_compositeDisposable);
        }
        public override void Dispose()
        {
            _compositeDisposable?.Dispose();
            _compositeDisposable = null;
        }
    }
}