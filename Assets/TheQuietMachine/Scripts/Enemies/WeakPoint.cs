using Unity.FPS.Game;
using UnityEngine;

namespace TheQuietMachine.Enemies
{
    [RequireComponent(typeof(Damageable))]
    public class WeakPoint : MonoBehaviour
    {
        [Header("Visual Pulse")]
        [SerializeField] Renderer weakPointRenderer;
        [SerializeField] Color pulseColor = new Color(1f, 0.5f, 0f, 1f);
        [SerializeField] float pulseSpeed = 2f;
        [SerializeField] float pulseIntensity = 3f;

        [Header("Exposure")]
        [SerializeField] bool startExposed = true;

        MaterialPropertyBlock m_Props;
        bool m_IsExposed;

        void Awake()
        {
            m_Props = new MaterialPropertyBlock();
            m_IsExposed = startExposed;

            var dmg = GetComponent<Damageable>();
            if (dmg != null && dmg.DamageMultiplier < 1.5f)
            {
                dmg.DamageMultiplier = 2.5f;
            }
        }

        void Update()
        {
            if (!m_IsExposed || weakPointRenderer == null) return;

            float pulse = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
            Color emissive = pulseColor * pulse * pulseIntensity;
            m_Props.SetColor("_EmissionColor", emissive);
            weakPointRenderer.SetPropertyBlock(m_Props);
        }

        public void SetExposed(bool exposed)
        {
            m_IsExposed = exposed;
            if (weakPointRenderer != null)
            {
                weakPointRenderer.gameObject.SetActive(exposed);
            }

            var col = GetComponent<Collider>();
            if (col != null)
            {
                col.enabled = exposed;
            }
        }
    }
}
