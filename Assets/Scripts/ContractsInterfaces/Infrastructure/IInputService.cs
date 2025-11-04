using System;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace DefaultNamespace.Application.Input
{
    public interface IInputService
    {
         Vector2 MouseScreenPosition { get; }
         Subject<Unit> OnMouseClicked { get; }
         void TogglePlayerInput(bool enabled);
         bool IsPointerOverGameObject();
    }

    public class InputService : IInputService, IInitializable, IDisposable
    {
        private readonly PlayerInputActions _inputScheme;
        public Vector2 MouseScreenPosition { get; private set; }
        public Subject<Unit> OnMouseClicked { get; private set; } = new Subject<Unit>();

        public InputService()
        {
            _inputScheme = new PlayerInputActions();
        }

        public void Initialize()
        {
            TogglePlayerInput(true);
            
            _inputScheme.PC.MouseScreenPosition.performed += UpdateMousePosition;
            _inputScheme.PC.MouseClick.performed += PerformMouseClick;
        }

        public void Dispose()
        {
            _inputScheme.PC.MouseScreenPosition.performed -= UpdateMousePosition;
            _inputScheme.PC.MouseClick.performed -= PerformMouseClick;
        }

        public void TogglePlayerInput(bool enabled)
        {
            if (enabled)
            {
                _inputScheme.PC.Enable();
                return;
            }
            
            _inputScheme.PC.Disable();
        }

        public bool IsPointerOverGameObject() => EventSystem.current.IsPointerOverGameObject();

        private void UpdateMousePosition(InputAction.CallbackContext callbackContext)
        {
            if (!_inputScheme.PC.MouseScreenPosition.enabled)
                return;

            MouseScreenPosition = callbackContext.ReadValue<Vector2>();
        }

        private void PerformMouseClick(InputAction.CallbackContext obj)
        {
            if (!_inputScheme.PC.MouseScreenPosition.enabled)
                return;
            
            OnMouseClicked.OnNext(Unit.Default);
        }
    }
}