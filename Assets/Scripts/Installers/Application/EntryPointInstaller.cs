using System.Collections.Generic;
using _Project.Scripts.Whisper_of_tea.Domain.Services;
using _Project.Scripts.Whisper_of_tea.Infrastructure.Persistence.Storages;
using DefaultNamespace.Application.Input;
using Domain.SO;
using MessagePipe;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Infrastructure.DI
{
    public class EntryPointInstaller : LifetimeScope
    {
        [Header("References")]
        [SerializeField] private List<RepositoryBase> _repositories;
        
        protected override void Configure(IContainerBuilder builder)
        {
            builder
                .Register<IRepositoriesProvider, RepositoriesProvider>(Lifetime.Singleton)
                .WithParameter(_repositories);

            builder
                .Register<IResourcesStorage, ResourcesStorage>(Lifetime.Singleton);
            
            builder
                .Register<InputService>(Lifetime.Singleton)
                .AsImplementedInterfaces();
            
            builder.RegisterMessagePipe();
            builder.RegisterBuildCallback(c => GlobalMessagePipe.SetProvider(c.AsServiceProvider()));
        }        
    }
}