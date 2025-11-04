using _Project.Scripts.Whisper_of_tea.Domain.ValueObjects;

namespace DefaultNamespace.Infrastructure.DTO
{
    public readonly struct ResourcesUpdatedDTO
    {
        public readonly Resource Resources;

        public ResourcesUpdatedDTO(Resource resources)
        {
            Resources = resources;
        }
    }
}