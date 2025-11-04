using System;
using UniRx;
using UnityEngine;
using VContainer.Unity;

namespace Infrastructure.UseCases
{
    public class BuildingFSM : IInitializable, IDisposable
    {
        private BuildingState _currentState;
        public ReactiveProperty<BuildingState> State { get; private set; }

        private readonly IBuildingPlacer _buildingPlacer;
        private IDisposable _subscriber;

        public BuildingFSM(IBuildingPlacer buildingPlacer)
        {
            State = new ReactiveProperty<BuildingState>(BuildingState.None);
            _buildingPlacer = buildingPlacer;
        }

        public void SetState(BuildingState state) => State.Value = state;

        private void HandleStateTransition(BuildingState state)
        {
        }

        public void Initialize()
        {
            _subscriber = State.Subscribe(HandleStateTransition);
        }


        public void Dispose()
        {
            _subscriber.Dispose();
        }
    }

    public interface IBuildingPlacer
    {
    }
}