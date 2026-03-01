using Unity.FPS.Game;
using TheQuietMachine.Core;
using UnityEngine;
using UnityEngine.AI;

namespace TheQuietMachine.Enemies
{
    [RequireComponent(typeof(MeleeEnemyController), typeof(BossPhaseManager))]
    public class HollowSentinelAI : MonoBehaviour
    {
        public enum BossState { Idle, Chase, Attack, Recover, Exposed, Dead }

        [Header("Attack Parameters")]
        [SerializeField] float slashComboDamage = 20f;
        [SerializeField] float thrustDamage = 25f;
        [SerializeField] float shockwaveDamage = 30f;
        [SerializeField] float arcBurstDamage = 35f;

        [SerializeField] float thrustLungeDistance = 2f;
        [SerializeField] float dashDistance = 4f;
        [SerializeField] float shockwaveRadius = 5f;
        [SerializeField] float arcBurstRadius = 8f;

        [Header("Timing")]
        [SerializeField] float baseAttackCooldown = 2f;
        [SerializeField] float phase2CooldownMultiplier = 0.7f;
        [SerializeField] float recoverDuration = 1f;
        [SerializeField] float exposedDuration = 2f;

        [Header("Weak Point")]
        [SerializeField] WeakPoint coreWeakPoint;

        [Header("Animation")]
        [SerializeField] Animator animator;

        [Header("VFX")]
        [SerializeField] GameObject shockwaveVfx;
        [SerializeField] GameObject arcBurstVfx;
        [SerializeField] Transform vfxSpawnPoint;

        public BossState CurrentState { get; private set; }

        MeleeEnemyController m_Controller;
        BossPhaseManager m_PhaseManager;
        float m_StateTimer;
        float m_LastAttackTime;
        bool m_IsDead;

        static readonly int AnimMoveSpeed = Animator.StringToHash("MoveSpeed");
        static readonly int AnimAttack = Animator.StringToHash("Attack");
        static readonly int AnimAttackType = Animator.StringToHash("AttackType");
        static readonly int AnimPhase2 = Animator.StringToHash("Phase2");
        static readonly int AnimDead = Animator.StringToHash("Dead");
        static readonly int AnimExposed = Animator.StringToHash("Exposed");

        // Attack type indices
        const int ATTACK_SLASH_COMBO = 0;
        const int ATTACK_THRUST = 1;
        const int ATTACK_SHOCKWAVE = 2;
        const int ATTACK_ARC_BURST = 3;
        const int ATTACK_DASH = 4;

        void Start()
        {
            m_Controller = GetComponent<MeleeEnemyController>();
            m_PhaseManager = GetComponent<BossPhaseManager>();

            m_Controller.onDetectedTarget += OnDetectedTarget;
            m_Controller.onLostTarget += OnLostTarget;
            m_Controller.Health.OnDie += OnDeath;

            m_PhaseManager.OnPhaseChanged += OnPhaseChanged;

            if (coreWeakPoint != null)
                coreWeakPoint.SetExposed(false);

            CurrentState = BossState.Idle;
        }

        void Update()
        {
            if (m_IsDead) return;

            UpdateStateTransitions();
            UpdateCurrentState();

            if (animator != null)
                animator.SetFloat(AnimMoveSpeed, m_Controller.NavMeshAgent.velocity.magnitude);
        }

        void UpdateStateTransitions()
        {
            switch (CurrentState)
            {
                case BossState.Idle:
                    if (m_Controller.KnownDetectedTarget != null)
                        CurrentState = BossState.Chase;
                    break;

                case BossState.Chase:
                    if (m_Controller.KnownDetectedTarget == null)
                    {
                        CurrentState = BossState.Idle;
                    }
                    else if (m_Controller.IsTargetInAttackRange &&
                             m_Controller.IsSeeingTarget &&
                             CanAttack())
                    {
                        CurrentState = BossState.Attack;
                        ChooseAttack();
                    }
                    break;

                case BossState.Recover:
                    m_StateTimer -= Time.deltaTime;
                    if (m_StateTimer <= 0f)
                        CurrentState = m_Controller.KnownDetectedTarget != null ? BossState.Chase : BossState.Idle;
                    break;

                case BossState.Exposed:
                    m_StateTimer -= Time.deltaTime;
                    if (m_StateTimer <= 0f)
                    {
                        if (coreWeakPoint != null) coreWeakPoint.SetExposed(false);
                        if (animator != null) animator.SetBool(AnimExposed, false);
                        CurrentState = m_Controller.KnownDetectedTarget != null ? BossState.Chase : BossState.Idle;
                    }
                    break;
            }
        }

        void UpdateCurrentState()
        {
            switch (CurrentState)
            {
                case BossState.Idle:
                    m_Controller.SetNavDestination(transform.position);
                    break;

                case BossState.Chase:
                    if (m_Controller.KnownDetectedTarget != null)
                    {
                        m_Controller.SetNavDestination(m_Controller.KnownDetectedTarget.transform.position);
                        m_Controller.OrientTowards(m_Controller.KnownDetectedTarget.transform.position);
                    }
                    break;

                case BossState.Attack:
                    m_Controller.SetNavDestination(transform.position);
                    if (m_Controller.KnownDetectedTarget != null)
                        m_Controller.OrientTowards(m_Controller.KnownDetectedTarget.transform.position);
                    break;

                case BossState.Recover:
                case BossState.Exposed:
                    m_Controller.SetNavDestination(transform.position);
                    break;
            }
        }

        bool CanAttack()
        {
            float cooldown = m_PhaseManager.CurrentPhase == 2
                ? baseAttackCooldown * phase2CooldownMultiplier
                : baseAttackCooldown;
            return Time.time >= m_LastAttackTime + cooldown;
        }

        void ChooseAttack()
        {
            int attack;

            if (m_PhaseManager.CurrentPhase == 1)
            {
                float roll = Random.value;
                if (roll < 0.4f) attack = ATTACK_SLASH_COMBO;
                else if (roll < 0.7f) attack = ATTACK_THRUST;
                else attack = ATTACK_SHOCKWAVE;
            }
            else
            {
                float roll = Random.value;
                if (roll < 0.25f) attack = ATTACK_SLASH_COMBO;
                else if (roll < 0.4f) attack = ATTACK_THRUST;
                else if (roll < 0.6f) attack = ATTACK_SHOCKWAVE;
                else if (roll < 0.8f) attack = ATTACK_ARC_BURST;
                else attack = ATTACK_DASH;
            }

            if (animator != null)
            {
                animator.SetInteger(AnimAttackType, attack);
                animator.SetTrigger(AnimAttack);
            }

            m_LastAttackTime = Time.time;
            m_Controller.RegisterAttack();
        }

        // --- Animation Event Callbacks ---

        public void OnSlashHitFrame()
        {
            DealDamageForward(slashComboDamage, m_Controller.MeleeAttackRange);
        }

        public void OnThrustHitFrame()
        {
            WarpForward(thrustLungeDistance);
            DealDamageForward(thrustDamage, m_Controller.MeleeAttackRange * 0.8f);
        }

        public void OnShockwaveHitFrame()
        {
            DealDamageAOE(shockwaveDamage, shockwaveRadius);
            SpawnVfx(shockwaveVfx);
        }

        public void OnArcBurstHitFrame()
        {
            DealDamageAOE(arcBurstDamage, arcBurstRadius);
            SpawnVfx(arcBurstVfx);
        }

        public void OnDashFrame()
        {
            WarpForward(dashDistance);
        }

        public void OnAttackFinished()
        {
            CurrentState = BossState.Recover;
            m_StateTimer = recoverDuration;
        }

        public void OnShockwaveFinished()
        {
            CurrentState = BossState.Exposed;
            m_StateTimer = exposedDuration;
            if (coreWeakPoint != null) coreWeakPoint.SetExposed(true);
            if (animator != null) animator.SetBool(AnimExposed, true);
        }

        void DealDamageForward(float damage, float range)
        {
            Vector3 center = transform.position + transform.forward * (range * 0.5f);
            Collider[] hits = Physics.OverlapSphere(center, range);
            var selfColliders = GetComponentsInChildren<Collider>();

            foreach (var hit in hits)
            {
                if (System.Array.IndexOf(selfColliders, hit) >= 0) continue;

                var damageable = hit.GetComponent<Damageable>();
                if (damageable == null) damageable = hit.GetComponentInParent<Damageable>();
                if (damageable != null)
                    damageable.InflictDamage(damage, false, gameObject);
            }
        }

        void DealDamageAOE(float damage, float radius)
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, radius);
            var selfColliders = GetComponentsInChildren<Collider>();

            foreach (var hit in hits)
            {
                if (System.Array.IndexOf(selfColliders, hit) >= 0) continue;

                var damageable = hit.GetComponent<Damageable>();
                if (damageable == null) damageable = hit.GetComponentInParent<Damageable>();
                if (damageable != null)
                    damageable.InflictDamage(damage, true, gameObject);
            }
        }

        void WarpForward(float distance)
        {
            NavMeshAgent agent = m_Controller.NavMeshAgent;
            Vector3 target = transform.position + transform.forward * distance;

            if (NavMesh.SamplePosition(target, out NavMeshHit navHit, distance, NavMesh.AllAreas))
            {
                agent.Warp(navHit.position);
            }
        }

        void SpawnVfx(GameObject prefab)
        {
            if (prefab == null) return;
            Transform spawn = vfxSpawnPoint != null ? vfxSpawnPoint : transform;
            var vfx = Instantiate(prefab, spawn.position, Quaternion.identity);
            Destroy(vfx, 3f);
        }

        void OnPhaseChanged(int phase)
        {
            if (animator != null)
                animator.SetBool(AnimPhase2, true);
        }

        void OnDetectedTarget()
        {
            if (CurrentState == BossState.Idle)
                CurrentState = BossState.Chase;
        }

        void OnLostTarget()
        {
            if (CurrentState == BossState.Chase)
                CurrentState = BossState.Idle;
        }

        void OnDeath()
        {
            m_IsDead = true;
            CurrentState = BossState.Dead;

            if (animator != null) animator.SetTrigger(AnimDead);
            m_Controller.NavMeshAgent.isStopped = true;

            var evt = new BossDefeatedEvent { Boss = gameObject };
            EventManager.Broadcast(evt);
        }
    }
}
