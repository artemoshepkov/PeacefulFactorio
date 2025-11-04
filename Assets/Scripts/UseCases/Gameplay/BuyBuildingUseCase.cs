using System;
using _Project.Scripts.Whisper_of_tea.Domain.Services;
using _Project.Scripts.Whisper_of_tea.Domain.ValueObjects;
using MessagePipe;
using UniRx;
using VContainer;
using VContainer.Unity;

namespace Infrastructure.UseCases
{
    public class BuyBuildingUseCase : IInitializable, IDisposable
    {
        [Inject] private readonly IResourcesStorage _resourcesStorage;
        
        [Inject] private readonly IPublisher<BoughtBuildingDTO> _boughtBuildingPublisher;
        [Inject] private readonly IPublisher<NotEnoughResourceToBuyDTO> _publisher;
        [Inject] private readonly ISubscriber<TryToBuyBuildingDTO> _subscriber;
        
        private CompositeDisposable _compositeDisposable;

        public void Initialize()
        {
            _compositeDisposable = new()
            {
                _subscriber.Subscribe(Handle),
            };
        }

        public void Dispose()
        {
            _compositeDisposable?.Dispose();
            _compositeDisposable = null;
        }

        private void Handle(TryToBuyBuildingDTO buildingToBuy)
        {
            if (!_resourcesStorage.TrySpendResource(new Resource(buildingToBuy.Price)))
            {
                _publisher.Publish(new NotEnoughResourceToBuyDTO(buildingToBuy.Price - _resourcesStorage.Resource.Value.Amount));
                return;
            }
            
            _boughtBuildingPublisher.Publish(new BoughtBuildingDTO(buildingToBuy.BuildingId));
        }
    }
}