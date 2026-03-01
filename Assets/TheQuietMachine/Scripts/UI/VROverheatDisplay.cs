using TheQuietMachine.Combat;
using TheQuietMachine.VR;
using UnityEngine;

namespace TheQuietMachine.UI
{
    public class VROverheatDisplay : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] OverheatSystem overheatSystem;

        [Header("Haptic Feedback")]
        [SerializeField] float warningThreshold = 0.7f;
        [SerializeField] float warningPulseInterval = 0.3f;

        DominantHandManager m_DominantHand;
        float m_PulseTimer;

        void Start()
        {
            m_DominantHand = GetComponentInParent<DominantHandManager>();
            if (overheatSystem == null)
                overheatSystem = GetComponentInParent<OverheatSystem>();
        }

        void Update()
        {
            if (overheatSystem == null || m_DominantHand == null) return;

            if (overheatSystem.IsOverheated)
            {
                m_PulseTimer -= Time.deltaTime;
                if (m_PulseTimer <= 0f)
                {
                    VRInputActions.SetHaptics(m_DominantHand.PrimaryController, 0.5f, 0.6f);
                    m_PulseTimer = warningPulseInterval;
                }
            }
            else if (overheatSystem.HeatRatio > warningThreshold)
            {
                float intensity = (overheatSystem.HeatRatio - warningThreshold) / (1f - warningThreshold);
                m_PulseTimer -= Time.deltaTime;
                if (m_PulseTimer <= 0f)
                {
                    VRInputActions.SetHaptics(m_DominantHand.PrimaryController, 0.2f, intensity * 0.3f);
                    m_PulseTimer = warningPulseInterval;
                }
            }
        }
    }
}
