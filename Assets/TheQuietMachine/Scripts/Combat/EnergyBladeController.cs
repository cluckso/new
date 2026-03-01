using Unity.FPS.Game;
using TheQuietMachine.Core;
using TheQuietMachine.VR;
using UnityEngine;

namespace TheQuietMachine.Combat
{
    public class EnergyBladeController : MonoBehaviour
    {
        [Header("Activation")]
        [SerializeField] float triggerThreshold = 0.7f;

        [Header("Blade Components")]
        [SerializeField] GameObject bladeMesh;
        [SerializeField] Collider bladeCollider;
        [SerializeField] TrailRenderer bladeTrail;
        [SerializeField] ParticleSystem energyGlow;

        [Header("Overheat Visuals")]
        [SerializeField] Renderer bladeRenderer;
        [SerializeField] Color normalColor = new Color(0.2f, 0.6f, 1f, 1f);
        [SerializeField] Color overheatColor = new Color(1f, 0.2f, 0.1f, 1f);

        [Header("Audio")]
        [SerializeField] AudioClip activateSound;
        [SerializeField] AudioClip deactivateSound;
        [SerializeField] AudioClip humLoop;

        DominantHandManager m_DominantHand;
        OverheatSystem m_OverheatSystem;
        BladeHitDetector m_HitDetector;
        AudioSource m_AudioSource;
        AudioSource m_HumSource;
        MaterialPropertyBlock m_MaterialProps;

        bool m_IsActive;

        void Awake()
        {
            m_DominantHand = GetComponentInParent<DominantHandManager>();
            m_OverheatSystem = GetComponentInParent<OverheatSystem>();
            m_HitDetector = GetComponentInChildren<BladeHitDetector>();
            m_AudioSource = GetComponent<AudioSource>();
            m_MaterialProps = new MaterialPropertyBlock();

            if (m_AudioSource == null)
                m_AudioSource = gameObject.AddComponent<AudioSource>();

            SetupHumAudio();
            DeactivateBlade();
        }

        void Start()
        {
            if (m_HitDetector != null && m_DominantHand != null)
            {
                GameObject owner = m_DominantHand.GetComponentInParent<Health>()?.gameObject ?? gameObject;
                m_HitDetector.Initialize(m_DominantHand.PrimaryController, m_OverheatSystem, owner);
            }
        }

        void SetupHumAudio()
        {
            if (humLoop == null) return;

            m_HumSource = gameObject.AddComponent<AudioSource>();
            m_HumSource.clip = humLoop;
            m_HumSource.loop = true;
            m_HumSource.playOnAwake = false;
            m_HumSource.spatialBlend = 1f;
            m_HumSource.volume = 0.3f;
        }

        void Update()
        {
            if (m_DominantHand == null) return;

            float triggerValue = VRInputActions.GetTrigger(m_DominantHand.PrimaryController);
            bool wantsActive = triggerValue > triggerThreshold;

            bool canActivate = m_OverheatSystem == null || !m_OverheatSystem.IsOverheated;

            if (wantsActive && canActivate && !m_IsActive)
            {
                ActivateBlade();
            }
            else if ((!wantsActive || !canActivate) && m_IsActive)
            {
                DeactivateBlade();
            }

            if (m_IsActive)
            {
                UpdateOverheatVisuals();
                UpdateHapticFeedback();
            }
        }

        void ActivateBlade()
        {
            m_IsActive = true;

            if (bladeMesh != null) bladeMesh.SetActive(true);
            if (bladeCollider != null) bladeCollider.enabled = true;
            if (bladeTrail != null) bladeTrail.emitting = true;
            if (energyGlow != null) energyGlow.Play();
            if (activateSound != null) m_AudioSource.PlayOneShot(activateSound);
            if (m_HumSource != null) m_HumSource.Play();

            EventManager.Broadcast(new BladeActivatedEvent());
        }

        void DeactivateBlade()
        {
            m_IsActive = false;

            if (bladeMesh != null) bladeMesh.SetActive(false);
            if (bladeCollider != null) bladeCollider.enabled = false;
            if (bladeTrail != null) bladeTrail.emitting = false;
            if (energyGlow != null) energyGlow.Stop();
            if (deactivateSound != null && m_AudioSource != null) m_AudioSource.PlayOneShot(deactivateSound);
            if (m_HumSource != null) m_HumSource.Stop();

            EventManager.Broadcast(new BladeDeactivatedEvent());
        }

        void UpdateOverheatVisuals()
        {
            if (bladeRenderer == null || m_OverheatSystem == null) return;

            Color currentColor = Color.Lerp(normalColor, overheatColor, m_OverheatSystem.HeatRatio);
            m_MaterialProps.SetColor("_EmissionColor", currentColor * 3f);
            bladeRenderer.SetPropertyBlock(m_MaterialProps);
        }

        void UpdateHapticFeedback()
        {
            if (m_OverheatSystem == null || m_DominantHand == null) return;

            float intensity = m_OverheatSystem.HeatRatio * 0.15f;
            if (intensity > 0.01f)
            {
                VRInputActions.SetHaptics(m_DominantHand.PrimaryController, 0.1f, intensity);
            }
        }

        public bool IsBladeActive => m_IsActive;
    }
}
