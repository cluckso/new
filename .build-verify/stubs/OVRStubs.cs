using UnityEngine;

public class OVRCameraRig : MonoBehaviour
{
    public Transform centerEyeAnchor { get; set; }
    public Transform leftHandAnchor { get; set; }
    public Transform rightHandAnchor { get; set; }
}

public static class OVRInput
{
    public enum Controller { None, LTouch, RTouch, Touch, Remote, Gamepad, LHand, RHand, Hands, Active, All }
    public enum Axis1D { PrimaryIndexTrigger, PrimaryHandTrigger, SecondaryIndexTrigger, SecondaryHandTrigger }
    public enum Axis2D { PrimaryThumbstick, SecondaryThumbstick, PrimaryTouchpad, SecondaryTouchpad }
    public enum Button { One, Two, Three, Four, PrimaryIndexTrigger, PrimaryHandTrigger, PrimaryThumbstick, PrimaryThumbstickUp, PrimaryThumbstickDown, PrimaryThumbstickLeft, PrimaryThumbstickRight, SecondaryIndexTrigger, SecondaryHandTrigger, SecondaryThumbstick, Start, Back, DpadUp, DpadDown, DpadLeft, DpadRight, Up, Down, Left, Right, Any }

    public static float Get(Axis1D axis, Controller controller = Controller.Active) { return 0f; }
    public static bool Get(Button button, Controller controller = Controller.Active) { return false; }
    public static Vector2 Get(Axis2D axis, Controller controller = Controller.Active) { return Vector2.zero; }
    public static bool GetDown(Button button, Controller controller = Controller.Active) { return false; }
    public static bool GetUp(Button button, Controller controller = Controller.Active) { return false; }
    public static Vector3 GetLocalControllerVelocity(Controller controller) { return Vector3.zero; }
    public static void SetControllerVibration(float frequency, float amplitude, Controller controller = Controller.Active) { }
}
