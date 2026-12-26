using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace VaultSignal
{
    /// <summary>
    /// Input System ile oyun arasındaki tek köprü.
    /// Diğer scriptler hangi tuşa basıldığını bilmez, yalnızca "dash istendi" bilgisini alır.
    /// </summary>
    public class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference dashAction;
        [SerializeField] private InputActionReference attackAction;
        [SerializeField] private InputActionReference interactAction;
        [SerializeField] private InputActionReference pauseAction;

        public event Action DashPressed;
        public event Action AttackPressed;
        public event Action InteractPressed;

        /// <summary>Hareket yönü; uzunluğu 0 ile 1 arasındadır.</summary>
        public Vector2 Move => moveAction.action.ReadValue<Vector2>();

        private void OnEnable()
        {
            dashAction.action.performed += OnDash;
            attackAction.action.performed += OnAttack;
            interactAction.action.performed += OnInteract;
            pauseAction.action.performed += OnPause;
            GameEvents.StateChanged += HandleStateChanged;

            // Pause ayrı bir haritada (System): oyun duraklamışken de çalışması gerekir.
            pauseAction.action.Enable();
        }

        private void OnDisable()
        {
            dashAction.action.performed -= OnDash;
            attackAction.action.performed -= OnAttack;
            interactAction.action.performed -= OnInteract;
            pauseAction.action.performed -= OnPause;
            GameEvents.StateChanged -= HandleStateChanged;

            pauseAction.action.Disable();
            moveAction.action.actionMap.Disable();
        }

        // Oyuncu tuşları yalnızca Playing durumunda açık.
        // Böylece menüde basılan Space, oyuna dönünce dash atmaz.
        private void HandleStateChanged(GameState state)
        {
            InputActionMap playerMap = moveAction.action.actionMap;

            if (state == GameState.Playing) playerMap.Enable();
            else playerMap.Disable();
        }

        private void OnDash(InputAction.CallbackContext context) => DashPressed?.Invoke();
        private void OnAttack(InputAction.CallbackContext context) => AttackPressed?.Invoke();
        private void OnInteract(InputAction.CallbackContext context) => InteractPressed?.Invoke();
        private void OnPause(InputAction.CallbackContext context) => GameEvents.RaisePauseRequested();
    }
}
