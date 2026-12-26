using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace VaultSignal
{
    /// <summary>
    /// Menü ekranları arasında gezinir (ana menü → ayarlar → geri). Açılan ekranlar bir yığında durur;
    /// geri tuşu en üsttekini kapatıp altındakini gösterir. Yeni ekran eklemek kod gerektirmez.
    /// </summary>
    public class MenuScreens : MonoBehaviour
    {
        [SerializeField] private GameObject firstScreen;
        [Tooltip("Esc / B tuşu.")]
        [SerializeField] private InputActionReference cancelAction;

        private readonly Stack<GameObject> opened = new Stack<GameObject>();
        // Geri dönünce imleç, ayrılınan butonda kalsın.
        private readonly Stack<GameObject> lastSelected = new Stack<GameObject>();

        private void OnEnable()
        {
            cancelAction.action.Enable();
            cancelAction.action.performed += HandleCancel;
            opened.Clear();
            lastSelected.Clear();
            foreach (Transform screen in transform) screen.gameObject.SetActive(false);
            Show(firstScreen);
            opened.Push(firstScreen);
        }

        private void OnDisable() => cancelAction.action.performed -= HandleCancel;

        /// <summary>Butonların OnClick'i bunu çağırır; parametre açılacak ekrandır.</summary>
        public void Open(GameObject screen)
        {
            lastSelected.Push(EventSystem.current.currentSelectedGameObject);
            opened.Peek().SetActive(false);
            opened.Push(screen);
            Show(screen);
        }

        public void Back()
        {
            if (opened.Count <= 1) return; // İlk ekranın gerisi yok.
            opened.Pop().SetActive(false);
            opened.Peek().SetActive(true);
            EventSystem.current.SetSelectedGameObject(lastSelected.Pop());
        }

        private void HandleCancel(InputAction.CallbackContext context) => Back();

        // Klavye ve gamepad gezinmesi, seçili bir öğe olmadan başlayamaz.
        private static void Show(GameObject screen)
        {
            screen.SetActive(true);
            EventSystem.current.SetSelectedGameObject(screen.GetComponentInChildren<Selectable>().gameObject);
        }
    }
}
