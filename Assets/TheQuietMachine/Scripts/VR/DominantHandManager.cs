using UnityEngine;

namespace TheQuietMachine.VR
{
    public enum HandType { Left, Right }

    public class DominantHandManager : MonoBehaviour
    {
        [SerializeField] HandType primaryHand = HandType.Right;

        [Header("Hand Anchors (auto-resolved from OVRCameraRig if null)")]
        [SerializeField] Transform leftHandAnchor;
        [SerializeField] Transform rightHandAnchor;

        public HandType PrimaryHand => primaryHand;

        public OVRInput.Controller PrimaryController =>
            primaryHand == HandType.Right ? OVRInput.Controller.RTouch : OVRInput.Controller.LTouch;

        public OVRInput.Controller SecondaryController =>
            primaryHand == HandType.Right ? OVRInput.Controller.LTouch : OVRInput.Controller.RTouch;

        public Transform PrimaryAnchor { get; private set; }
        public Transform SecondaryAnchor { get; private set; }

        void Awake()
        {
            ResolveAnchors();
        }

        public void SetPrimaryHand(HandType hand)
        {
            primaryHand = hand;
            ResolveAnchors();
        }

        void ResolveAnchors()
        {
            if (leftHandAnchor == null || rightHandAnchor == null)
            {
                var rig = GetComponentInChildren<OVRCameraRig>();
                if (rig != null)
                {
                    leftHandAnchor = rig.leftHandAnchor;
                    rightHandAnchor = rig.rightHandAnchor;
                }
            }

            if (primaryHand == HandType.Right)
            {
                PrimaryAnchor = rightHandAnchor;
                SecondaryAnchor = leftHandAnchor;
            }
            else
            {
                PrimaryAnchor = leftHandAnchor;
                SecondaryAnchor = rightHandAnchor;
            }
        }
    }
}
