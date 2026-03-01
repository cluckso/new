using Unity.FPS.Game;
using TheQuietMachine.VR;
using UnityEngine;
using UnityEngine.UI;

namespace TheQuietMachine.UI
{
    public class VRHealthDisplay : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] Image healthFillImage;
        [SerializeField] Canvas wristCanvas;

        [Header("Colors")]
        [SerializeField] Color healthyColor = Color.green;
        [SerializeField] Color criticalColor = Color.red;
        [SerializeField] float criticalThreshold = 0.3f;

        Health m_Health;
        DominantHandManager m_DominantHand;

        void Start()
        {
            m_Health = GetComponentInParent<Health>();
            m_DominantHand = GetComponentInParent<DominantHandManager>();

            if (wristCanvas != null && m_DominantHand != null && m_DominantHand.SecondaryAnchor != null)
            {
                wristCanvas.transform.SetParent(m_DominantHand.SecondaryAnchor);
                wristCanvas.transform.localPosition = new Vector3(0f, 0.05f, 0.1f);
                wristCanvas.transform.localRotation = Quaternion.Euler(30f, 0f, 0f);
                wristCanvas.transform.localScale = Vector3.one * 0.001f;
            }
        }

        void Update()
        {
            if (m_Health == null || healthFillImage == null) return;

            float ratio = m_Health.GetRatio();
            healthFillImage.fillAmount = ratio;
            healthFillImage.color = ratio <= criticalThreshold
                ? Color.Lerp(criticalColor, healthyColor, ratio / criticalThreshold)
                : healthyColor;
        }
    }
}
