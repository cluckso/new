using UnityEngine;

namespace TheQuietMachine.VR
{
    public static class VRInputActions
    {
        public static float GetTrigger(OVRInput.Controller controller)
        {
            return OVRInput.Get(OVRInput.Axis1D.PrimaryIndexTrigger, controller);
        }

        public static float GetGrip(OVRInput.Controller controller)
        {
            return OVRInput.Get(OVRInput.Axis1D.PrimaryHandTrigger, controller);
        }

        public static bool GetButtonDown(OVRInput.Button button, OVRInput.Controller controller)
        {
            return OVRInput.GetDown(button, controller);
        }

        public static bool GetButton(OVRInput.Button button, OVRInput.Controller controller)
        {
            return OVRInput.Get(button, controller);
        }

        public static Vector2 GetThumbstick(OVRInput.Controller controller)
        {
            return OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick, controller);
        }

        public static Vector3 GetControllerVelocity(OVRInput.Controller controller)
        {
            return OVRInput.GetLocalControllerVelocity(controller);
        }

        public static void SetHaptics(OVRInput.Controller controller, float frequency, float amplitude)
        {
            OVRInput.SetControllerVibration(frequency, amplitude, controller);
        }
    }
}
