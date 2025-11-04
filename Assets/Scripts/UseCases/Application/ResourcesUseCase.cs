using System;
using _Project.Scripts.Whisper_of_tea.Domain.Services;
using _Project.Scripts.Whisper_of_tea.Domain.ValueObjects;
using DefaultNamespace.Infrastructure.DTO;
using MessagePipe;
using UniRx;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace DefaultNamespace.Infrastructure.UseCases
{
    public class ResourcesUseCase : IInitializable, IDisposable
    {
        [Inject] private readonly IResourcesStorage _resourcesStorage;
        [Inject] private readonly ISubscriber<AddResourcesRequestDTO> _subscriberAdd;
        [Inject] private readonly ISubscriber<SpendResourcesRequestDTO> _subscriberSpend;
        
        private CompositeDisposable _disposables = new();

        public void Initialize()
        {
            _disposables.Add(
                _subscriberAdd.Subscribe(Handle)
                );
            
            _disposables.Add(
                _subscriberSpend.Subscribe(Handle)
            );
        }

        public void Dispose()
        {
            _disposables?.Dispose();
            _disposables = null;
        }
        
        public void Handle(AddResourcesRequestDTO message)
        {
            AddResource(message);
        }
        
        public void Handle(SpendResourcesRequestDTO message)
        {
            SpendResource(message);
        }

        private void SpendResource(SpendResourcesRequestDTO message)
        {
            if (!_resourcesStorage.TrySpendResource(new Resource(message.AmountToSpend)))
                Debug.Log("Not enough resources!");
        }

        private void AddResource(AddResourcesRequestDTO message)
        {
            _resourcesStorage.AddResource(new Resource(message.AmountToAdd));
        }
    }
}