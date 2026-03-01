using Unity.FPS.Game;
using TheQuietMachine.Core;
using TheQuietMachine.VR;
using UnityEngine;

namespace TheQuietMachine.Implant
{
    public class ImplantResonance : MonoBehaviour
    {
        [Header("Detection")]
        [SerializeField] float detectionRadius = 5f;
        [SerializeField] LayerMask resonanceLayer;
        [SerializeField] float scanInterval = 0.5f;

        [Header("Audio")]
        [SerializeField] AudioClip humLoop;
        [SerializeField] AudioClip whisperClip;
        [SerializeField] float maxHumVolume = 0.6f;

        [Header("Haptics")]
        [SerializeField] float maxHapticIntensity = 0.4f;

        DominantHandManager m_DominantHand;
        AudioSource m_HumSource;
        AudioSource m_WhisperSource;
        float m_ScanTimer;
        float m_ClosestDistance = float.MaxValue;
        bool m_WhisperTriggered;

        void Start()
        {
            m_DominantHand = GetComponentInParent<DominantHandManager>();

            if (humLoop != null)
            {
                m_HumSource = gameObject.AddComponent<AudioSource>();
                m_HumSource.clip = humLoop;
                m_HumSource.loop = true;
                m_HumSource.playOnAwake = false;
                m_HumSource.volume = 0f;
                m_HumSource.spatialBlend = 0f;
            }

            m_WhisperSource = gameObject.AddComponent<AudioSource>();
            m_WhisperSource.playOnAwake = false;
            m_WhisperSource.spatialBlend = 0f;

            EventManager.AddListener<BossDefeatedEvent>(OnBossDefeated);
        }

        void Update()
        {
            m_ScanTimer -= Time.deltaTime;
            if (m_ScanTimer <= 0f)
            {
                m_ScanTimer = scanInterval;
                ScanForResonance();
            }

            UpdateFeedback();
        }

        void ScanForResonance()
        {
            m_ClosestDistance = float.MaxValue;

            Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius, resonanceLayer);
            foreach (var hit in hits)
            {
                float dist = Vector3.Distance(transform.position, hit.transform.position);
                if (dist < m_ClosestDistance)
                    m_ClosestDistance = dist;
            }
        }

        void UpdateFeedback()
        {
            if (m_ClosestDistance >= detectionRadius)
            {
                if (m_HumSource != null && m_HumSource.isPlaying)
                {
                    m_HumSource.volume = Mathf.Lerp(m_HumSource.volume, 0f, Time.deltaTime * 3f);
                    if (m_HumSource.volume < 0.01f) m_HumSource.Stop();
                }
                return;
            }

            float proximity = 1f - (m_ClosestDistance / detectionRadius);

            if (m_HumSource != null)
            {
                if (!m_HumSource.isPlaying) m_HumSource.Play();
                m_HumSource.volume = Mathf.Lerp(m_HumSource.volume, maxHumVolume * proximity, Time.deltaTime * 3f);
            }

            if (m_DominantHand != null)
            {
                float haptic = maxHapticIntensity * proximity;
                VRInputActions.SetHaptics(m_DominantHand.PrimaryController, 0.05f, haptic);
                VRInputActions.SetHaptics(m_DominantHand.SecondaryController, 0.05f, haptic * 0.5f);
            }
        }

        void OnBossDefeated(BossDefeatedEvent evt)
        {
            if (m_WhisperTriggered) return;
            m_WhisperTriggered = true;

            if (whisperClip != null && m_WhisperSource != null)
                m_WhisperSource.PlayOneShot(whisperClip);

            if (m_DominantHand != null)
            {
                VRInputActions.SetHaptics(m_DominantHand.PrimaryController, 0.5f, 0.8f);
                VRInputActions.SetHaptics(m_DominantHand.SecondaryController, 0.5f, 0.8f);
                Invoke(nameof(StopWhisperHaptics), 1.5f);
            }

            EventManager.Broadcast(new ImplantWhisperEvent());
        }

        void StopWhisperHaptics()
        {
            if (m_DominantHand != null)
            {
                VRInputActions.SetHaptics(m_DominantHand.PrimaryController, 0f, 0f);
                VRInputActions.SetHaptics(m_DominantHand.SecondaryController, 0f, 0f);
            }
        }

        void OnDestroy()
        {
            EventManager.RemoveListener<BossDefeatedEvent>(OnBossDefeated);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0f, 1f, 1f, 0.3f);
            Gizmos.DrawSphere(transform.position, detectionRadius);
        }
    }
}
