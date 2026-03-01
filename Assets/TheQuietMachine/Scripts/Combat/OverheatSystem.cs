using System;
using Unity.FPS.Game;
using TheQuietMachine.Core;
using UnityEngine;

namespace TheQuietMachine.Combat
{
    public class OverheatSystem : MonoBehaviour
    {
        [Header("Heat Parameters")]
        [SerializeField] float maxHeat = 100f;
        [SerializeField] float heatPerHit = 15f;
        [SerializeField] float coolRate = 20f;
        [SerializeField] float overheatCooldown = 2f;

        public float CurrentHeat { get; private set; }
        public bool IsOverheated { get; private set; }
        public float HeatRatio => CurrentHeat / maxHeat;

        public event Action OnOverheat;
        public event Action OnCooldownComplete;

        float m_OverheatTimer;

        void Update()
        {
            if (IsOverheated)
            {
                m_OverheatTimer -= Time.deltaTime;
                if (m_OverheatTimer <= 0f)
                {
                    IsOverheated = false;
                    CurrentHeat = 0f;
                    OnCooldownComplete?.Invoke();
                    EventManager.Broadcast(new OverheatRecoveredEvent());
                }
            }
            else
            {
                CurrentHeat = Mathf.Max(0f, CurrentHeat - coolRate * Time.deltaTime);
            }
        }

        public void AddHeat()
        {
            if (IsOverheated) return;

            CurrentHeat += heatPerHit;
            if (CurrentHeat >= maxHeat)
            {
                IsOverheated = true;
                m_OverheatTimer = overheatCooldown;
                OnOverheat?.Invoke();
                EventManager.Broadcast(new OverheatEvent());
            }
        }
    }
}
