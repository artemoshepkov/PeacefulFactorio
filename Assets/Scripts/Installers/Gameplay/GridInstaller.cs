using DefaultNamespace.Application.Input;
using DefaultNamespace.Application.UseCases;
using Infrastructure.UseCases;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Infrastructure.DI
{
    public class GridInstaller : LifetimeScope
    {
        [Header("References")]
        [SerializeField] private LayerMask _mask;
        [SerializeField] private Transform _cursorTransform;
        [SerializeField] private Grid _grid;
        [SerializeField] private Camera _camera;

        protected override void Configure(IContainerBuilder builder)
        {
            builder
                .RegisterInstance(_grid)
                .AsSelf();

            builder
                .Register<IRaycastService, RaycastService>(Lifetime.Singleton)
                .WithParameter(_camera);
            
            ConfigureUseCases(builder); 
        }

        private void ConfigureUseCases(IContainerBuilder builder)
        {
            builder
                .RegisterEntryPoint<GridInitializationUseCase>();
            
            builder
                .Register<GridRaycastUseCase>(Lifetime.Singleton)
                .WithParameter(_mask)
                .WithParameter(_cursorTransform)
                .WithParameter(_grid)
                .AsImplementedInterfaces();

            builder
                .Register<BuyBuildingUseCase>(Lifetime.Singleton)
                .AsImplementedInterfaces();
            
            builder
                .Register<BuildingAddUseCase>(Lifetime.Singleton)
                .AsImplementedInterfaces();
        }
    }
}