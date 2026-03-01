using Unity.FPS.Game;
using UnityEngine;

namespace TheQuietMachine.Enemies
{
    [RequireComponent(typeof(MeleeEnemyController))]
    public class DormantFrameAI : MonoBehaviour
    {
        public enum AIState { Idle, Chase, Attack, Recover, Dead }

        [Header("Attack")]
        [SerializeField] float recoverDuration = 0.7f;
        [SerializeField] float meleeHitRadius = 1.5f;
        [SerializeField] Transform meleeHitPoint;

        [Header("Animation")]
        [SerializeField] Animator animator;

        [Header("VFX")]
        [SerializeField] ParticleSystem[] onDetectVfx;
        [SerializeField] AudioClip onDetectSfx;
        [SerializeField] ParticleSystem[] randomHitSparks;

        public AIState CurrentState { get; private set; }

        MeleeEnemyController m_Controller;
        float m_RecoverTimer;
        int m_ChosenAttack;

        static readonly int AnimMoveSpeed = Animator.StringToHash("MoveSpeed");
        static readonly int AnimAttack = Animator.StringToHash("Attack");
        static readonly int AnimAttackType = Animator.StringToHash("AttackType");
        static readonly int AnimAlerted = Animator.StringToHash("Alerted");
        static readonly int AnimOnDamaged = Animator.StringToHash("OnDamaged");
        static readonly int AnimDead = Animator.StringToHash("Dead");

        void Start()
        {
            m_Controller = GetComponent<MeleeEnemyController>();
            m_Controller.onAttack += OnAttackEvent;
            m_Controller.onDetectedTarget += OnDetectedTarget;
            m_Controller.onLostTarget += OnLostTarget;
            m_Controller.onDamaged += OnDamaged;

            m_Controller.SetPathDestinationToClosestNode();
            m_Controller.Health.OnDie += OnDeath;

            CurrentState = AIState.Idle;
        }

        void Update()
        {
            if (CurrentState == AIState.Dead) return;

            UpdateStateTransitions();
            UpdateCurrentState();

            if (animator != null)
            {
                float speed = m_Controller.NavMeshAgent.velocity.magnitude;
                animator.SetFloat(AnimMoveSpeed, speed);
            }
        }

        void UpdateStateTransitions()
        {
            switch (CurrentState)
            {
                case AIState.Idle:
                    if (m_Controller.KnownDetectedTarget != null)
                        CurrentState = AIState.Chase;
                    break;

                case AIState.Chase:
                    if (m_Controller.KnownDetectedTarget == null)
                    {
                        CurrentState = AIState.Idle;
                    }
                    else if (m_Controller.IsTargetInAttackRange &&
                             m_Controller.IsSeeingTarget &&
                             m_Controller.CanAttack())
                    {
                        CurrentState = AIState.Attack;
                        ChooseAttack();
                    }
                    break;

                case AIState.Attack:
                    break;

                case AIState.Recover:
                    m_RecoverTimer -= Time.deltaTime;
                    if (m_RecoverTimer <= 0f)
                    {
                        CurrentState = m_Controller.KnownDetectedTarget != null ? AIState.Chase : AIState.Idle;
                    }
                    break;
            }
        }

        void UpdateCurrentState()
        {
            switch (CurrentState)
            {
                case AIState.Idle:
                    m_Controller.UpdatePathDestination();
                    m_Controller.SetNavDestination(m_Controller.GetDestinationOnPath());
                    break;

                case AIState.Chase:
                    if (m_Controller.KnownDetectedTarget != null)
                    {
                        m_Controller.SetNavDestination(m_Controller.KnownDetectedTarget.transform.position);
                        m_Controller.OrientTowards(m_Controller.KnownDetectedTarget.transform.position);
                    }
                    break;

                case AIState.Attack:
                    m_Controller.SetNavDestination(transform.position);
                    if (m_Controller.KnownDetectedTarget != null)
                        m_Controller.OrientTowards(m_Controller.KnownDetectedTarget.transform.position);
                    break;

                case AIState.Recover:
                    m_Controller.SetNavDestination(transform.position);
                    break;
            }
        }

        void ChooseAttack()
        {
            m_ChosenAttack = Random.Range(0, 2);

            if (animator != null)
            {
                animator.SetInteger(AnimAttackType, m_ChosenAttack);
                animator.SetTrigger(AnimAttack);
            }

            m_Controller.RegisterAttack();
        }

        // Called by animation event
        public void OnMeleeHitFrame()
        {
            Vector3 hitPos = meleeHitPoint != null ? meleeHitPoint.position : transform.position + transform.forward;
            m_Controller.DealMeleeDamage(hitPos, meleeHitRadius);
        }

        // Called by animation event
        public void OnAttackFinished()
        {
            CurrentState = AIState.Recover;
            m_RecoverTimer = recoverDuration;
        }

        void OnAttackEvent() { }

        void OnDetectedTarget()
        {
            if (CurrentState == AIState.Idle)
                CurrentState = AIState.Chase;

            if (onDetectVfx != null)
                foreach (var vfx in onDetectVfx) vfx.Play();

            if (onDetectSfx != null)
                AudioUtility.CreateSFX(onDetectSfx, transform.position, AudioUtility.AudioGroups.EnemyDetection, 1f);

            if (animator != null)
                animator.SetBool(AnimAlerted, true);
        }

        void OnLostTarget()
        {
            if (CurrentState == AIState.Chase || CurrentState == AIState.Attack)
                CurrentState = AIState.Idle;

            if (onDetectVfx != null)
                foreach (var vfx in onDetectVfx) vfx.Stop();

            if (animator != null)
                animator.SetBool(AnimAlerted, false);
        }

        void OnDamaged()
        {
            if (randomHitSparks != null && randomHitSparks.Length > 0)
            {
                int n = Random.Range(0, randomHitSparks.Length);
                randomHitSparks[n].Play();
            }

            if (animator != null)
                animator.SetTrigger(AnimOnDamaged);
        }

        void OnDeath()
        {
            CurrentState = AIState.Dead;

            if (animator != null)
                animator.SetTrigger(AnimDead);

            m_Controller.NavMeshAgent.isStopped = true;
        }
    }
}
