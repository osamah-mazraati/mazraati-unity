using UnityEngine;
using Mazraati.Farming;

namespace Mazraati.Core
{
    /// <summary>Turns a tap or a click on the farm into a plot selection.</summary>
    public class PlotSelector : MonoBehaviour
    {
        public delegate void PlotTapped(FarmPlot plot);

        private Camera cam;
        private PlotTapped onTapped;
        private Vector2 pressPosition;
        private float pressTime;
        private bool pressed;

        public void Initialize(Camera targetCamera, PlotTapped callback)
        {
            cam = targetCamera;
            onTapped = callback;
        }

        private void Update()
        {
            if (cam == null) return;

            if (InputCompat.TouchCount > 0)
            {
                HandleTouch(InputCompat.GetTouch(0));
                return;
            }

            if (InputCompat.MouseDown)
            {
                pressed = true;
                pressPosition = InputCompat.MousePosition;
                pressTime = Time.unscaledTime;
            }
            else if (InputCompat.MouseUp && pressed)
            {
                pressed = false;
                Vector2 delta = (Vector2)InputCompat.MousePosition - pressPosition;
                if (delta.magnitude < 25f && Time.unscaledTime - pressTime < 0.7f)
                {
                    TrySelect(InputCompat.MousePosition);
                }
            }
        }

        private void HandleTouch(Touch touch)
        {
            if (touch.phase == TouchPhase.Began)
            {
                pressed = true;
                pressPosition = touch.position;
                pressTime = Time.unscaledTime;
            }
            else if ((touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) && pressed)
            {
                pressed = false;
                Vector2 delta = touch.position - pressPosition;
                if (delta.magnitude < 30f && Time.unscaledTime - pressTime < 0.7f)
                {
                    TrySelect(touch.position);
                }
            }
        }

        private void TrySelect(Vector3 screenPosition)
        {
            Ray ray = cam.ScreenPointToRay(screenPosition);
            RaycastHit hit;
            if (!Physics.Raycast(ray, out hit, 300f)) return;

            FarmPlot plot = hit.collider.GetComponent<FarmPlot>();
            if (plot == null) plot = hit.collider.GetComponentInParent<FarmPlot>();
            if (plot == null) return;

            if (onTapped != null) onTapped(plot);
        }
    }
}
