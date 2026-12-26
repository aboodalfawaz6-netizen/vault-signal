using TMPro;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>Kalan EMP ve ses yemi haklarını gösterir. Bitince yazı soluklaşır.</summary>
    public class GadgetView : MonoBehaviour
    {
        [SerializeField] private TMP_Text empText;
        [SerializeField] private TMP_Text decoyText;
        [SerializeField, Range(0f, 1f)] private float emptyAlpha = 0.35f;

        private void OnEnable()
        {
            GameEvents.EmpChargesChanged += ShowEmp;
            GameEvents.DecoyChargesChanged += ShowDecoy;
        }

        private void OnDisable()
        {
            GameEvents.EmpChargesChanged -= ShowEmp;
            GameEvents.DecoyChargesChanged -= ShowDecoy;
        }

        private void ShowEmp(int charges) => Show(empText, charges);
        private void ShowDecoy(int charges) => Show(decoyText, charges);

        private void Show(TMP_Text text, int charges)
        {
            text.text = charges.ToString();
            text.alpha = charges > 0 ? 1f : emptyAlpha;
        }
    }
}
