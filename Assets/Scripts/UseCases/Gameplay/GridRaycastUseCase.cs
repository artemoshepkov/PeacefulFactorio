using System;
using DefaultNamespace.Application.Input;
using DefaultNamespace.Infrastructure.DTO;
using MessagePipe;
using UniRx;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace DefaultNamespace.Application.UseCases
{
    public class GridRaycastUseCase : IInitializable, ITickable, IDisposable
    {
        [Inject] private readonly IRaycastService _raycastService;
        [Inject] private readonly IInputService _inputService;
        [Inject] private readonly IPublisher<SelectedIndexesChangedDTO> _publisher;
        
        private LayerMask _mask;
        private Transform _cursorTransform;
        private Grid _grid;
        
        private ReactiveProperty<Vector3Int> _lastSelectedCellIndexes = new(Vector3Int.zero);
        private IDisposable _disposable;

        public GridRaycastUseCase(LayerMask mask, Transform cursorTransform, Grid grid)
        {
            _mask = mask;
            _cursorTransform = cursorTransform;
            _grid = grid;
            
        }

        public void Initialize()
        {
           _disposable = _lastSelectedCellIndexes.Subscribe(indexes => _publisher.Publish((new SelectedIndexesChangedDTO(indexes))));
        }

        public void Tick()
        {
            Vector2 mousePos = _inputService.MouseScreenPosition;

            if (!_raycastService.RaycastFromScreenPoint(mousePos, out RaycastHit hit, _mask))
                return;
         
            // #TODO: remove from here
            _cursorTransform.position = hit.point;

            _lastSelectedCellIndexes.Value = _grid.WorldToCell(hit.point);
        }

        public void Dispose()
        {
            _disposable?.Dispose();
            _disposable = null;
        }
    }
}