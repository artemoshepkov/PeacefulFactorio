using System;
using _Project.Scripts.Whisper_of_tea.Domain.Services;
using _Project.Scripts.Whisper_of_tea.Infrastructure.Persistence.Storages;
using _Project.Scripts.Whisper_of_tea.Presentation.Presenters;
using _Project.Scripts.Whisper_of_tea.Presentation.Views;
using DefaultNamespace.Infrastructure.DTO;
using DefaultNamespace.Infrastructure.UseCases;
using MessagePipe;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Infrastructure.DI
{
    public class UIInstaller : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder
                .RegisterComponentInHierarchy<ResourcesView>()
                .As<IInitializable>()
                .AsSelf();
            
            builder
                .Register<ResourcesPresenter>(Lifetime.Singleton)
                .As<IInitializable, IDisposable>();
            
            ConfigureUseCases(builder);
        }

        private void ConfigureUseCases(IContainerBuilder builder)
        {
            builder
                .Register<ResourcesObserver>(Lifetime.Singleton)
                .AsImplementedInterfaces();
            
            builder
                .Register<ResourcesUseCase>(Lifetime.Singleton)
                .AsImplementedInterfaces();
        }
    }
}