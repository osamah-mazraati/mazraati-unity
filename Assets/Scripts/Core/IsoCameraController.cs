using UnityEngine;
using Mazraati.Settings;

namespace Mazraati.Core
{
    /// <summary>
    /// Isometric camera: one finger drags to pan, two fingers pinch to zoom. In the editor the
    /// mouse works the same way (drag to pan, wheel to zoom).
    /// </summary>
    public class IsoCameraController : MonoBehaviour
    {
        public float MinZoom = GameSettings.CameraMinZoom;
        public float MaxZoom = GameSettings.CameraMaxZoom;
        public float PanLimitX = 12f;
        public float PanLimitZ = 12f;

        private Camera cam;
        private float lastPinchDistance;
        private bool pinching;

        public void Configure(Camera targetCamera, float limitX, float limitZ)
        {
            cam = targetCamera;
            PanLimitX = limitX;
            PanLimitZ = limitZ;
        }

        private void Awake()
        {
            if (cam == null) cam = GetComponent<Camera>();
        }

        private void Update()
        {
            if (cam == null) return;

            if (InputCompat.TouchCount > 0)
            {
                HandleTouches();
            }
            else
            {
                HandleMouse();
            }

            ClampPosition();
        }

        private void HandleTouches()
        {
            int count = InputCompat.TouchCount;

            if (count == 1)
            {
                Touch touch = InputCompat.GetTouch(0);
                if (touch.phase == TouchPhase.Moved)
                {
                    Pan(touch.deltaPosition);
                }
                pinching = false;
                return;
            }

            if (count >= 2)
            {
                Touch a = InputCompat.GetTouch(0);
                Touch b = InputCompat.GetTouch(1);
                float distance = Vector2.Distance(a.position, b.position);

                if (!pinching)
                {
                    lastPinchDistance = distance;
                    pinching = true;
                }
                else
                {
                    float delta = distance - lastPinchDistance;
                    lastPinchDistance = distance;
                    Zoom(-delta * 0.02f);
                }

                Vector2 movement = (a.deltaPosition + b.deltaPosition) * 0.5f;
                Pan(movement);
            }
        }

        private void HandleMouse()
        {
            if (InputCompat.MouseHeld)
            {
                Vector3 current = InputCompat.MousePosition;
                Pan(new Vector2(current.x - lastMouse.x, current.y - lastMouse.y));
                lastMouse = current;
            }
            else
            {
                lastMouse = InputCompat.MousePosition;
            }

            float scroll = InputCompat.ScrollDelta;
            if (Mathf.Abs(scroll) > 0.01f) Zoom(-scroll * 0.8f);
        }

        private Vector3 lastMouse;

        private void Pan(Vector2 deltaPixels)
        {
            if (cam == null || deltaPixels.sqrMagnitude < 0.0001f) return;

            float unitsPerPixel = (cam.orthographicSize * 2f) / Mathf.Max(1f, Screen.height);
            Vector3 right = transform.right;
            Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;

            Vector3 move = (right * deltaPixels.x + forward * deltaPixels.y) * unitsPerPixel;
            transform.position += move;
        }

        private void Zoom(float delta)
        {
            if (cam == null) return;
            cam.orthographicSize = Mathf.Clamp(cam.orthographicSize + delta, MinZoom, MaxZoom);
        }

        private void ClampPosition()
        {
            Vector3 position = transform.position;
            position.x = Mathf.Clamp(position.x, -PanLimitX, PanLimitX);
            position.z = Mathf.Clamp(position.z, -PanLimitZ, PanLimitZ);
            transform.position = position;
        }
    }
}
