using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Levo.Core;

namespace Levo.Player
{
    /// <summary>
    /// The ONLY class that touches input devices. Implements IPlayerInput so every other
    /// script stays independent of keyboards and mice. To change a key, edit it here only.
    /// </summary>
    public class PlayerInputReader : MonoBehaviour, IPlayerInput, IKeyBindings
    {
        InputAction moveAction, lookAction, jumpAction, grabAction, primaryAction, cancelAction,
                    quickSaveAction, quickLoadAction, settingsAction, throwAction, lookKeysAction;
        Dictionary<string, InputAction> rebindable;

        public Vector2 Move => moveAction.ReadValue<Vector2>();
        [SerializeField] float keyLookPixelsPerSecond = 500f;   // arrow-key look speed, as if the mouse moved this fast

        /// <summary>Mouse movement plus the arrow keys, so the game can be played without a mouse.</summary>
        public Vector2 Look =>
            lookAction.ReadValue<Vector2>() + lookKeysAction.ReadValue<Vector2>() * (keyLookPixelsPerSecond * Time.deltaTime);
        public bool JumpPressed => jumpAction.WasPressedThisFrame();
        public bool JumpHeld => jumpAction.IsPressed();
        public bool GrabPressed => grabAction.WasPressedThisFrame();
        public bool PrimaryPressed => primaryAction.WasPressedThisFrame();
        public bool CancelPressed => cancelAction.WasPressedThisFrame();
        public bool QuickSavePressed => quickSaveAction.WasPressedThisFrame();
        public bool QuickLoadPressed => quickLoadAction.WasPressedThisFrame();
        public bool ThrowPressed => throwAction.WasPressedThisFrame();
        public bool SettingsPressed => settingsAction.WasPressedThisFrame();

        /// <summary>True if the named action (Move, Look, Jump, Grab, Throw) has at least one keyboard binding.</summary>
        public bool HasKeyboardBinding(string actionName)
        {
            InputAction action;
            switch (actionName)
            {
                case "Move": action = moveAction; break;
                case "Look": action = lookKeysAction; break;
                case "Jump": action = jumpAction; break;
                case "Grab": action = grabAction; break;
                case "Throw": action = throwAction; break;
                default: return false;
            }
            if (action == null) return false;
            foreach (var binding in action.bindings)
                if (binding.effectivePath != null && binding.effectivePath.StartsWith("<Keyboard>/")) return true;
            return false;
        }

        // ---- IKeyBindings: the only place a key can be changed at runtime ----
        public string GetBinding(string action) =>
            rebindable != null && rebindable.TryGetValue(action, out InputAction a) ? a.bindings[0].effectivePath : null;

        public string GetDefaultBinding(string action) =>
            rebindable != null && rebindable.TryGetValue(action, out InputAction a) ? a.bindings[0].path : null;

        public bool TrySetBinding(string action, string path)
        {
            if (rebindable == null || string.IsNullOrEmpty(path) || !rebindable.TryGetValue(action, out InputAction a))
                return false;
            bool wasEnabled = a.enabled;
            if (wasEnabled) a.Disable();
            a.ApplyBindingOverride(0, path);
            if (wasEnabled) a.Enable();
            return true;
        }

        void Awake()
        {
            moveAction = new InputAction("Move", InputActionType.Value);
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");

            lookAction = new InputAction("Look", InputActionType.Value, "<Mouse>/delta");
            jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
            grabAction = new InputAction("Grab", InputActionType.Button, "<Keyboard>/e");
            primaryAction = new InputAction("Primary", InputActionType.Button, "<Mouse>/leftButton");
            cancelAction = new InputAction("Cancel", InputActionType.Button, "<Keyboard>/escape");
            quickSaveAction = new InputAction("QuickSave", InputActionType.Button, "<Keyboard>/f5");
            quickLoadAction = new InputAction("QuickLoad", InputActionType.Button, "<Keyboard>/f9");
            settingsAction = new InputAction("Settings", InputActionType.Button, "<Keyboard>/tab");
            throwAction = new InputAction("Throw", InputActionType.Button, "<Keyboard>/q");

            lookKeysAction = new InputAction("LookKeys", InputActionType.Value);
            lookKeysAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");

            rebindable = new Dictionary<string, InputAction>
            {
                { BindingNames.Jump, jumpAction },
                { BindingNames.Grab, grabAction },
                { BindingNames.QuickSave, quickSaveAction },
                { BindingNames.QuickLoad, quickLoadAction }
            };
        }

        void OnEnable()
        {
            moveAction.Enable(); lookAction.Enable(); jumpAction.Enable();
            grabAction.Enable(); primaryAction.Enable(); cancelAction.Enable();
            quickSaveAction.Enable(); quickLoadAction.Enable(); settingsAction.Enable();
            throwAction.Enable(); lookKeysAction.Enable();
        }

        void OnDisable()
        {
            moveAction.Disable(); lookAction.Disable(); jumpAction.Disable();
            grabAction.Disable(); primaryAction.Disable(); cancelAction.Disable();
            quickSaveAction.Disable(); quickLoadAction.Disable(); settingsAction.Disable();
            throwAction.Disable(); lookKeysAction.Disable();
        }

        void OnDestroy()
        {
            moveAction?.Dispose(); lookAction?.Dispose(); jumpAction?.Dispose();
            grabAction?.Dispose(); primaryAction?.Dispose(); cancelAction?.Dispose();
            quickSaveAction?.Dispose(); quickLoadAction?.Dispose(); settingsAction?.Dispose();
            throwAction?.Dispose(); lookKeysAction?.Dispose();
        }
    }
}
