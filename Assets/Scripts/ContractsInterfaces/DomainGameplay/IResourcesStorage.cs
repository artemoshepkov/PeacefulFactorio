using _Project.Scripts.Whisper_of_tea.Domain.ValueObjects;
using UniRx;

namespace _Project.Scripts.Whisper_of_tea.Domain.Services
{
    public interface IResourcesStorage
    {
        public IReadOnlyReactiveProperty<Resource> Resource { get; }
        
        public void AddResource(Resource resource);
        public bool TrySpendResource(Resource resource);
    }
} 