using UnityEngine;
using Unity.FPS.Game;

namespace TheQuietMachine.Core
{
    public class PlayerStats : MonoBehaviour
    {
        public float MaxHealth = 100f;

        Health m_Health;

        void Awake()
        {
            m_Health = GetComponentInChildren<Health>();
        }

        public void RestoreHealth()
        {
            if (m_Health != null)
            {
                m_Health.CurrentHealth = m_Health.MaxHealth;
            }
        }

        public float GetHealthRatio()
        {
            return m_Health != null ? m_Health.GetRatio() : 1f;
        }
    }
}
