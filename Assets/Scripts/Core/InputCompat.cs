using UnityEngine;

namespace Mazraati.Core
{
    /// <summary>
    /// Reads the classic Input class and never throws. If the project is set to the new Input
    /// System only, every call fails: we log one clear message instead of spamming the console.
    /// </summary>
    public static class InputCompat
    {
        private static bool checkedAvailability;
        private static bool available = true;

        public static bool Available
        {
            get
            {
                if (checkedAvailability) return available;
                checkedAvailability = true;
                try
                {
                    bool probe = Input.GetMouseButton(0);
                    available = true;
                }
                catch (System.Exception)
                {
                    available = false;
                    Debug.LogError("Mazraati: this project uses the new Input System only. " +
                        "Open Edit > Project Settings > Player > Other Settings > Active Input Handling " +
                        "and choose Both, then press Play again.");
                }
                return available;
            }
        }

        public static int TouchCount
        {
            get
            {
                if (!Available) return 0;
                try { return Input.touchCount; }
                catch (System.Exception) { return 0; }
            }
        }

        public static Touch GetTouch(int index)
        {
            try { return Input.GetTouch(index); }
            catch (System.Exception) { return new Touch(); }
        }

        public static bool MouseDown
        {
            get { if (!Available) return false; try { return Input.GetMouseButtonDown(0); } catch (System.Exception) { return false; } }
        }

        public static bool MouseHeld
        {
            get { if (!Available) return false; try { return Input.GetMouseButton(0); } catch (System.Exception) { return false; } }
        }

        public static bool MouseUp
        {
            get { if (!Available) return false; try { return Input.GetMouseButtonUp(0); } catch (System.Exception) { return false; } }
        }

        public static Vector3 MousePosition
        {
            get { try { return Input.mousePosition; } catch (System.Exception) { return Vector3.zero; } }
        }

        public static float ScrollDelta
        {
            get { if (!Available) return 0f; try { return Input.mouseScrollDelta.y; } catch (System.Exception) { return 0f; } }
        }
    }
}
