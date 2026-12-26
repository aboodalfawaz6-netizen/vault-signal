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
        [SerializeField] private InputActionReference sneakAction;
        [SerializeField] private InputActionReference empAction;
        [SerializeField] private InputActionReference decoyAction;
        [SerializeField] private InputActionReference pauseAction;
        [SerializeField] private InputActionReference debugViewAction;

        public event Action DashPressed;
        public event Action AttackPressed;
        public event Action InteractPressed;
        public event Action EmpPressed;
        public event Action DecoyPressed;

        /// <summary>Hareket yönü; uzunluğu 0 ile 1 arasındadır.</summary>
        public Vector2 Move => moveAction.action.ReadValue<Vector2>();

        /// <summary>Sızma tuşu basılı tutulduğu sürece true.</summary>
        public bool IsSneakHeld => sneakAction.action.IsPressed();

        private void OnEnable()
        {
            dashAction.action.performed += OnDash;
            attackAction.action.performed += OnAttack;
            interactAction.action.performed += OnInteract;
            empAction.action.performed += OnEmp;
            decoyAction.action.performed += OnDecoy;
            pauseAction.action.performed += OnPause;
            debugViewAction.action.performed += OnDebugView;
            GameEvents.StateChanged += HandleStateChanged;

            // Pause ayrı bir haritada (System): oyun duraklamışken de çalışması gerekir.
            pauseAction.action.Enable();
            debugViewAction.action.Enable();
        }

        private void OnDisable()
        {
            dashAction.action.performed -= OnDash;
            attackAction.action.performed -= OnAttack;
            interactAction.action.performed -= OnInteract;
            empAction.action.performed -= OnEmp;
            decoyAction.action.performed -= OnDecoy;
            pauseAction.action.performed -= OnPause;
            debugViewAction.action.performed -= OnDebugView;
            GameEvents.StateChanged -= HandleStateChanged;

            pauseAction.action.Disable();
            debugViewAction.action.Disable();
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
        private void OnEmp(InputAction.CallbackContext context) => EmpPressed?.Invoke();
        private void OnDecoy(InputAction.CallbackContext context) => DecoyPressed?.Invoke();
        private void OnDebugView(InputAction.CallbackContext context) => GameEvents.RaiseDebugViewToggled();
        private void OnPause(InputAction.CallbackContext context) => GameEvents.RaisePauseRequested();
    }
}
