using Unity.FPS.Game;
using UnityEngine;
using UnityEngine.UI;

namespace TheQuietMachine.UI
{
    public class BossHealthBar : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] Health bossHealth;
        [SerializeField] Image healthFillImage;
        [SerializeField] Canvas worldCanvas;
        [SerializeField] float heightAboveBoss = 3f;

        [Header("Colors")]
        [SerializeField] Color phase1Color = new Color(0.8f, 0.2f, 0.2f, 1f);
        [SerializeField] Color phase2Color = new Color(1f, 0.4f, 0f, 1f);

        Camera m_MainCamera;
        bool m_IsPhase2;

        void Start()
        {
            m_MainCamera = Camera.main;

            if (bossHealth != null)
            {
                bossHealth.OnDie += OnBossDied;
            }
        }

        void Update()
        {
            if (bossHealth == null || healthFillImage == null) return;

            healthFillImage.fillAmount = bossHealth.GetRatio();
            healthFillImage.color = m_IsPhase2 ? phase2Color : phase1Color;

            if (worldCanvas != null)
            {
                worldCanvas.transform.position =
                    bossHealth.transform.position + Vector3.up * heightAboveBoss;

                if (m_MainCamera != null)
                    worldCanvas.transform.LookAt(m_MainCamera.transform);
            }
        }

        public void SetPhase2()
        {
            m_IsPhase2 = true;
        }

        void OnBossDied()
        {
            if (worldCanvas != null)
                worldCanvas.gameObject.SetActive(false);
        }
    }
}
