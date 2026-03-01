using Unity.FPS.Game;
using UnityEngine;

namespace TheQuietMachine.VR
{
    [RequireComponent(typeof(UnityEngine.CharacterController))]
    public class VRPlayerRig : MonoBehaviour
    {
        [Header("Locomotion")]
        [SerializeField] float moveSpeed = 3f;
        [SerializeField] float snapTurnAngle = 45f;
        [SerializeField] float snapTurnDeadzone = 0.6f;
        [SerializeField] float gravityForce = -9.81f;

        [Header("References")]
        [SerializeField] OVRCameraRig cameraRig;
        [SerializeField] Transform groundCheck;
        [SerializeField] float groundDistance = 0.2f;
        [SerializeField] LayerMask groundMask = ~0;

        DominantHandManager m_DominantHand;
        UnityEngine.CharacterController m_CharacterController;
        Health m_Health;
        float m_VerticalVelocity;
        bool m_SnapTurnReady = true;

        void Awake()
        {
            m_DominantHand = GetComponent<DominantHandManager>();
            m_CharacterController = GetComponent<UnityEngine.CharacterController>();
            m_Health = GetComponent<Health>();

            if (cameraRig == null)
                cameraRig = GetComponentInChildren<OVRCameraRig>();
        }

        void Start()
        {
            if (m_Health != null)
            {
                m_Health.OnDie += OnPlayerDeath;
            }
        }

        void Update()
        {
            HandleLocomotion();
            HandleSnapTurn();
            HandleGravity();
        }

        void HandleLocomotion()
        {
            Vector2 stick = VRInputActions.GetThumbstick(m_DominantHand.SecondaryController);

            if (stick.sqrMagnitude < 0.01f) return;

            Transform headTransform = cameraRig.centerEyeAnchor;
            Vector3 forward = Vector3.ProjectOnPlane(headTransform.forward, Vector3.up).normalized;
            Vector3 right = Vector3.ProjectOnPlane(headTransform.right, Vector3.up).normalized;

            Vector3 moveDir = (forward * stick.y + right * stick.x) * moveSpeed;
            m_CharacterController.Move(moveDir * Time.deltaTime);
        }

        void HandleSnapTurn()
        {
            Vector2 stick = VRInputActions.GetThumbstick(m_DominantHand.PrimaryController);

            if (Mathf.Abs(stick.x) > snapTurnDeadzone && m_SnapTurnReady)
            {
                float direction = Mathf.Sign(stick.x);
                transform.RotateAround(cameraRig.centerEyeAnchor.position, Vector3.up, snapTurnAngle * direction);
                m_SnapTurnReady = false;
            }

            if (Mathf.Abs(stick.x) < 0.3f)
            {
                m_SnapTurnReady = true;
            }
        }

        void HandleGravity()
        {
            bool grounded = groundCheck != null &&
                            Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

            if (grounded && m_VerticalVelocity < 0f)
            {
                m_VerticalVelocity = -2f;
            }
            else
            {
                m_VerticalVelocity += gravityForce * Time.deltaTime;
            }

            m_CharacterController.Move(Vector3.up * m_VerticalVelocity * Time.deltaTime);
        }

        void OnPlayerDeath()
        {
            PlayerDeathEvent playerDeathEvent = Events.PlayerDeathEvent;
            EventManager.Broadcast(playerDeathEvent);
        }
    }
}
