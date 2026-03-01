using System.Collections;
using UnityEngine;

namespace TheQuietMachine.Combat
{
    public class HitstopEffect : MonoBehaviour
    {
        [SerializeField] float hitstopTimeScale = 0.05f;
        [SerializeField] float hitstopDuration = 0.05f;

        static HitstopEffect s_Instance;
        bool m_IsActive;

        void Awake()
        {
            if (s_Instance != null && s_Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            s_Instance = this;
        }

        public static void Trigger()
        {
            if (s_Instance != null && !s_Instance.m_IsActive)
            {
                s_Instance.StartCoroutine(s_Instance.HitstopCoroutine());
            }
        }

        IEnumerator HitstopCoroutine()
        {
            m_IsActive = true;
            Time.timeScale = hitstopTimeScale;
            yield return new WaitForSecondsRealtime(hitstopDuration);
            Time.timeScale = 1f;
            m_IsActive = false;
        }
    }
}
