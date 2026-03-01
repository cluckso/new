using Unity.FPS.Game;
using TheQuietMachine.VR;
using UnityEngine;

namespace TheQuietMachine.Combat
{
    [RequireComponent(typeof(Collider))]
    public class BladeHitDetector : MonoBehaviour
    {
        [Header("Damage")]
        [SerializeField] float baseDamage = 20f;
        [SerializeField] float maxVelocityReference = 4f;
        [SerializeField] float minDamageMultiplier = 0.3f;
        [SerializeField] float maxDamageMultiplier = 2f;

        [Header("VFX")]
        [SerializeField] GameObject hitEffectPrefab;

        [Header("Haptics")]
        [SerializeField] float hapticFrequency = 0.3f;
        [SerializeField] float hapticAmplitude = 0.5f;
        [SerializeField] float hapticDuration = 0.1f;

        [Header("Cooldown")]
        [SerializeField] float hitCooldown = 0.15f;

        OVRInput.Controller m_Controller;
        OverheatSystem m_OverheatSystem;
        GameObject m_Owner;
        float m_LastHitTime;

        public void Initialize(OVRInput.Controller controller, OverheatSystem overheatSystem, GameObject owner)
        {
            m_Controller = controller;
            m_OverheatSystem = overheatSystem;
            m_Owner = owner;
        }

        void OnTriggerEnter(Collider other)
        {
            if (Time.time - m_LastHitTime < hitCooldown) return;

            var damageable = other.GetComponent<Damageable>();
            if (damageable == null)
                damageable = other.GetComponentInParent<Damageable>();

            if (damageable == null) return;
            if (damageable.Health != null && damageable.Health.gameObject == m_Owner) return;

            Vector3 velocity = VRInputActions.GetControllerVelocity(m_Controller);
            float velocityMagnitude = velocity.magnitude;
            float damageMultiplier = Mathf.Clamp(
                velocityMagnitude / maxVelocityReference,
                minDamageMultiplier,
                maxDamageMultiplier
            );

            float finalDamage = baseDamage * damageMultiplier;
            damageable.InflictDamage(finalDamage, false, m_Owner);

            if (hitEffectPrefab != null)
            {
                Vector3 hitPoint = other.ClosestPoint(transform.position);
                var vfx = Instantiate(hitEffectPrefab, hitPoint, Quaternion.identity);
                Destroy(vfx, 2f);
            }

            VRInputActions.SetHaptics(m_Controller, hapticFrequency, hapticAmplitude);
            Invoke(nameof(StopHaptics), hapticDuration);

            if (m_OverheatSystem != null)
            {
                m_OverheatSystem.AddHeat();
            }

            HitstopEffect.Trigger();

            m_LastHitTime = Time.time;
        }

        void StopHaptics()
        {
            VRInputActions.SetHaptics(m_Controller, 0f, 0f);
        }
    }
}
