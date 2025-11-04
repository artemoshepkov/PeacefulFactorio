using UnityEngine;

namespace DefaultNamespace.Application.Input
{
    public interface IRaycastService
    {
        bool RaycastFromScreenPoint(Vector2 screenPoint, out RaycastHit hit, LayerMask mask, float maxDistance = 1000f);
    }

    public class RaycastService : IRaycastService
    {
        private Camera _camera;

        public RaycastService(Camera camera)
        {
            _camera = camera;
        }

        public bool RaycastFromScreenPoint(Vector2 screenPoint, out RaycastHit hit, LayerMask mask, float maxDistance = 1000f)
        {
            var ray = _camera.ScreenPointToRay(screenPoint);
            return Physics.Raycast(ray, out hit, maxDistance, mask);
        }
    }
}