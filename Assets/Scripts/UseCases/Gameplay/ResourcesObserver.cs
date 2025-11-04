using System;
using _Project.Scripts.Whisper_of_tea.Domain.Services;
using _Project.Scripts.Whisper_of_tea.Domain.ValueObjects;
using DefaultNamespace.Infrastructure.DTO;
using MessagePipe;
using UniRx;
using VContainer;
using VContainer.Unity;

namespace DefaultNamespace.Infrastructure.UseCases
{
    public class ResourcesObserver : IInitializable, IDisposable
    {
        [Inject] private readonly IResourcesStorage _resourcesStorage;
        [Inject] private readonly IPublisher<ResourcesUpdatedDTO> _publisher;
        
        private IDisposable _disposable;

        public void Initialize()
        {
            _disposable = _resourcesStorage.Resource.Subscribe(Publish);
        }

        public void Dispose()
        {
            _disposable?.Dispose();
            _disposable = null;
        }

        private void Publish(Resource resource) => _publisher.Publish(new ResourcesUpdatedDTO(resource));
    }
}