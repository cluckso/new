using System;
using Unity.FPS.Game;
using TheQuietMachine.Core;
using UnityEngine;

namespace TheQuietMachine.Enemies
{
    public class BossPhaseManager : MonoBehaviour
    {
        [SerializeField] float phase2Threshold = 0.3f;

        public int CurrentPhase { get; private set; } = 1;
        public event Action<int> OnPhaseChanged;

        Health m_Health;
        bool m_Phase2Triggered;

        void Start()
        {
            m_Health = GetComponent<Health>();
            if (m_Health != null)
            {
                m_Health.OnDamaged += CheckPhaseTransition;
            }
        }

        void CheckPhaseTransition(float damage, GameObject source)
        {
            if (m_Phase2Triggered || m_Health == null) return;

            if (m_Health.GetRatio() <= phase2Threshold)
            {
                m_Phase2Triggered = true;
                CurrentPhase = 2;
                OnPhaseChanged?.Invoke(2);

                var evt = new BossPhaseChangedEvent { Phase = 2 };
                EventManager.Broadcast(evt);
            }
        }
    }
}
