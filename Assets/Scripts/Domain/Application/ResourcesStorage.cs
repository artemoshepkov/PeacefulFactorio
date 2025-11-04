using _Project.Scripts.Whisper_of_tea.Domain.Services;
using _Project.Scripts.Whisper_of_tea.Domain.ValueObjects;
using UniRx;

namespace _Project.Scripts.Whisper_of_tea.Infrastructure.Persistence.Storages
{
    public class ResourcesStorage : IResourcesStorage
    {
        private ReactiveProperty<Resource> _resources = new(new(0));
        
        public IReadOnlyReactiveProperty<Resource> Resource => _resources;
        
        public void AddResource(Resource resource)
        {
            _resources.Value = _resources.Value + resource;
        }

        public bool TrySpendResource(Resource resource)
        {
            if (_resources.Value.Amount < resource.Amount)
                return false;
            
            _resources.Value = _resources.Value - resource;
            return true;
        }
    }
}