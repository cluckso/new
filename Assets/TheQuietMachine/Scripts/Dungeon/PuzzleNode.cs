using UnityEngine;
using UnityEngine.Events;

namespace TheQuietMachine.Dungeon
{
    public class PuzzleNode : MonoBehaviour
    {
        [Header("Visual")]
        [SerializeField] Renderer nodeRenderer;
        [SerializeField] Color inactiveColor = Color.gray;
        [SerializeField] Color activeColor = new Color(0.3f, 0.8f, 1f, 1f);
        [SerializeField] float glowIntensity = 2f;
        [SerializeField] float pulseSpeed = 1.5f;

        [Header("Activation")]
        [SerializeField] float activationDistance = 2f;
        [SerializeField] LayerMask playerLayer;

        [Header("Events")]
        public UnityEvent OnActivated;

        MaterialPropertyBlock m_Props;
        bool m_IsActivated;
        bool m_PlayerNearby;

        void Awake()
        {
            m_Props = new MaterialPropertyBlock();
            SetColor(inactiveColor, 0f);
        }

        void Update()
        {
            if (m_IsActivated)
            {
                float pulse = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
                SetColor(activeColor, glowIntensity * pulse);
                return;
            }

            Collider[] nearby = Physics.OverlapSphere(transform.position, activationDistance, playerLayer);
            m_PlayerNearby = nearby.Length > 0;

            if (m_PlayerNearby)
            {
                float approach = (Mathf.Sin(Time.time * pulseSpeed * 2f) + 1f) * 0.5f;
                SetColor(Color.Lerp(inactiveColor, activeColor, approach), glowIntensity * 0.3f * approach);
            }
        }

        public void Activate()
        {
            if (m_IsActivated) return;
            m_IsActivated = true;
            OnActivated?.Invoke();
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") && !m_IsActivated)
            {
                Activate();
            }
        }

        void SetColor(Color color, float intensity)
        {
            if (nodeRenderer == null) return;
            m_Props.SetColor("_EmissionColor", color * intensity);
            nodeRenderer.SetPropertyBlock(m_Props);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, activationDistance);
        }
    }
}
