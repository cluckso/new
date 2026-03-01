using System.Collections.Generic;
using Unity.FPS.Game;
using Unity.FPS.AI;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

namespace TheQuietMachine.Enemies
{
    [RequireComponent(typeof(Health), typeof(Actor), typeof(NavMeshAgent))]
    public class MeleeEnemyController : MonoBehaviour
    {
        [Header("Melee Parameters")]
        public float MeleeAttackRange = 2.5f;
        public float MeleeDamage = 15f;
        public float AttackCooldown = 1.5f;

        [Header("General")]
        public float PathReachingRadius = 2f;
        public float OrientationSpeed = 10f;
        public float DeathDuration = 1f;

        [Header("Flash on Hit")]
        public Material BodyMaterial;
        [GradientUsageAttribute(true)]
        public Gradient OnHitBodyGradient;
        public float FlashOnHitDuration = 0.5f;

        [Header("Sounds")]
        public AudioClip DamageTick;

        [Header("VFX")]
        public GameObject DeathVfx;
        public Transform DeathVfxSpawnPoint;

        [Header("Loot")]
        public GameObject LootPrefab;
        [Range(0, 1)] public float DropRate = 0f;

        public UnityAction onAttack;
        public UnityAction onDetectedTarget;
        public UnityAction onLostTarget;
        public UnityAction onDamaged;

        public PatrolPath PatrolPath { get; set; }
        public GameObject KnownDetectedTarget => DetectionModule.KnownDetectedTarget;
        public bool IsTargetInAttackRange => DetectionModule.IsTargetInAttackRange;
        public bool IsSeeingTarget => DetectionModule.IsSeeingTarget;
        public bool HadKnownTarget => DetectionModule.HadKnownTarget;
        public NavMeshAgent NavMeshAgent { get; private set; }
        public DetectionModule DetectionModule { get; private set; }
        public Health Health { get; private set; }

        int m_PathDestinationNodeIndex;
        EnemyManager m_EnemyManager;
        ActorsManager m_ActorsManager;
        Actor m_Actor;
        Collider[] m_SelfColliders;
        float m_LastTimeDamaged = float.NegativeInfinity;
        float m_LastAttackTime = float.NegativeInfinity;
        bool m_WasDamagedThisFrame;

        List<MeleeEnemyController.RendererIndexData> m_BodyRenderers = new List<RendererIndexData>();
        MaterialPropertyBlock m_BodyFlashMaterialPropertyBlock;

        [System.Serializable]
        public struct RendererIndexData
        {
            public Renderer Renderer;
            public int MaterialIndex;
        }

        void Start()
        {
            m_EnemyManager = FindObjectOfType<EnemyManager>();
            m_ActorsManager = FindObjectOfType<ActorsManager>();
            if (m_EnemyManager != null) m_EnemyManager.RegisterEnemy((MonoBehaviour)this);

            Health = GetComponent<Health>();
            m_Actor = GetComponent<Actor>();
            NavMeshAgent = GetComponent<NavMeshAgent>();
            m_SelfColliders = GetComponentsInChildren<Collider>();

            Health.OnDie += OnDie;
            Health.OnDamaged += OnDamaged;

            var detectionModules = GetComponentsInChildren<DetectionModule>();
            if (detectionModules.Length > 0)
            {
                DetectionModule = detectionModules[0];
                DetectionModule.onDetectedTarget += OnDetectedTarget;
                DetectionModule.onLostTarget += OnLostTarget;
            }

            var navigationModules = GetComponentsInChildren<NavigationModule>();
            if (navigationModules.Length > 0)
            {
                NavMeshAgent.speed = navigationModules[0].MoveSpeed;
                NavMeshAgent.angularSpeed = navigationModules[0].AngularSpeed;
                NavMeshAgent.acceleration = navigationModules[0].Acceleration;
            }

            foreach (var r in GetComponentsInChildren<Renderer>(true))
            {
                for (int i = 0; i < r.sharedMaterials.Length; i++)
                {
                    if (r.sharedMaterials[i] == BodyMaterial)
                        m_BodyRenderers.Add(new RendererIndexData { Renderer = r, MaterialIndex = i });
                }
            }

            m_BodyFlashMaterialPropertyBlock = new MaterialPropertyBlock();
        }

        void Update()
        {
            if (transform.position.y < -20f)
            {
                Destroy(gameObject);
                return;
            }

            if (DetectionModule != null)
                DetectionModule.HandleTargetDetection(m_Actor, m_SelfColliders);

            if (OnHitBodyGradient != null && m_BodyFlashMaterialPropertyBlock != null)
            {
                Color c = OnHitBodyGradient.Evaluate((Time.time - m_LastTimeDamaged) / FlashOnHitDuration);
                m_BodyFlashMaterialPropertyBlock.SetColor("_EmissionColor", c);
                foreach (var data in m_BodyRenderers)
                    data.Renderer.SetPropertyBlock(m_BodyFlashMaterialPropertyBlock, data.MaterialIndex);
            }

            m_WasDamagedThisFrame = false;
        }

        public bool CanAttack()
        {
            return Time.time >= m_LastAttackTime + AttackCooldown;
        }

        public void RegisterAttack()
        {
            m_LastAttackTime = Time.time;
            onAttack?.Invoke();
        }

        public void DealMeleeDamage(Vector3 position, float radius)
        {
            Collider[] hits = Physics.OverlapSphere(position, radius);
            foreach (var hit in hits)
            {
                if (System.Array.IndexOf(m_SelfColliders, hit) >= 0) continue;

                var damageable = hit.GetComponent<Damageable>();
                if (damageable == null) damageable = hit.GetComponentInParent<Damageable>();
                if (damageable != null)
                {
                    damageable.InflictDamage(MeleeDamage, false, gameObject);
                }
            }
        }

        public void OrientTowards(Vector3 lookPosition)
        {
            Vector3 lookDir = Vector3.ProjectOnPlane(lookPosition - transform.position, Vector3.up).normalized;
            if (lookDir.sqrMagnitude > 0f)
            {
                Quaternion target = Quaternion.LookRotation(lookDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.deltaTime * OrientationSpeed);
            }
        }

        public void SetNavDestination(Vector3 destination)
        {
            if (NavMeshAgent != null && NavMeshAgent.isActiveAndEnabled)
                NavMeshAgent.SetDestination(destination);
        }

        public void SetPathDestinationToClosestNode()
        {
            if (PatrolPath == null || PatrolPath.PathNodes.Count == 0) return;

            int closest = 0;
            for (int i = 0; i < PatrolPath.PathNodes.Count; i++)
            {
                if (PatrolPath.GetDistanceToNode(transform.position, i) <
                    PatrolPath.GetDistanceToNode(transform.position, closest))
                {
                    closest = i;
                }
            }
            m_PathDestinationNodeIndex = closest;
        }

        public Vector3 GetDestinationOnPath()
        {
            if (PatrolPath != null && PatrolPath.PathNodes.Count > 0)
                return PatrolPath.GetPositionOfPathNode(m_PathDestinationNodeIndex);
            return transform.position;
        }

        public void UpdatePathDestination()
        {
            if (PatrolPath == null || PatrolPath.PathNodes.Count == 0) return;

            if ((transform.position - GetDestinationOnPath()).magnitude <= PathReachingRadius)
            {
                m_PathDestinationNodeIndex = (m_PathDestinationNodeIndex + 1) % PatrolPath.PathNodes.Count;
            }
        }

        void OnDetectedTarget() => onDetectedTarget?.Invoke();
        void OnLostTarget() => onLostTarget?.Invoke();

        void OnDamaged(float damage, GameObject source)
        {
            if (source != null && source.GetComponent<MeleeEnemyController>() == null)
            {
                if (DetectionModule != null) DetectionModule.OnDamaged(source);
                onDamaged?.Invoke();
                m_LastTimeDamaged = Time.time;

                if (DamageTick != null && !m_WasDamagedThisFrame)
                    AudioUtility.CreateSFX(DamageTick, transform.position, AudioUtility.AudioGroups.DamageTick, 0f);

                m_WasDamagedThisFrame = true;
            }
        }

        void OnDie()
        {
            if (DeathVfx != null && DeathVfxSpawnPoint != null)
            {
                var vfx = Instantiate(DeathVfx, DeathVfxSpawnPoint.position, Quaternion.identity);
                Destroy(vfx, 5f);
            }

            if (m_EnemyManager != null) m_EnemyManager.UnregisterEnemy((MonoBehaviour)this);

            if (DropRate > 0 && LootPrefab != null && Random.value <= DropRate)
                Instantiate(LootPrefab, transform.position, Quaternion.identity);

            Destroy(gameObject, DeathDuration);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, MeleeAttackRange);

            if (DetectionModule != null)
            {
                Gizmos.color = Color.blue;
                Gizmos.DrawWireSphere(transform.position, DetectionModule.DetectionRange);
            }
        }
    }
}
