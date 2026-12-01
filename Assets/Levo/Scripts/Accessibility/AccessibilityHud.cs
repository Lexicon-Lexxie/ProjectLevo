using System;
using System.Collections.Generic;
using UnityEngine;
using Levo.Core;
using Levo.Interaction;
using Levo.Puzzle;

namespace Levo.Accessibility
{
    /// <summary>
    /// On-screen help: a crosshair, a hint for what the player can do right now ("Press E to pick up"),
    /// and a short message when something happens (picked up, released, a plate pressed).
    /// Every piece of text sits on a dark panel, so it stays readable on any background (see ContrastMath tests).
    /// Text size is adjustable with Text Scale. Put it on the Player next to PhysicsGrabber.
    /// </summary>
    public class AccessibilityHud : MonoBehaviour
    {
        [SerializeField] Transform cameraTransform;
        [SerializeField, Range(0.75f, 3f)] float textScale = 1.25f;
        [SerializeField] float crosshairSize = 14f;
        [SerializeField] float toastSeconds = 3f;

        PhysicsGrabber grabber;
        IKeyBindings keys;
        readonly List<KeyValuePair<PuzzleTrigger, Action<bool>>> subscriptions =
            new List<KeyValuePair<PuzzleTrigger, Action<bool>>>();
        bool hasGrabbed;
        string toast = "";
        float toastUntil;
        GUIStyle style;

        public string CurrentPrompt { get; private set; } = "";
        /// <summary>The controls reminder stays on screen until the player has picked something up once.</summary>
        public bool ControlsHintVisible => !hasGrabbed;
        public string ControlsHint { get; private set; } = "";
        public string CurrentToast => Time.unscaledTime <= toastUntil ? toast : "";

        public float TextScale
        {
            get => textScale;
            set => textScale = Mathf.Clamp(value, 0.75f, 3f);
        }

        void Awake()
        {
            grabber = GetComponent<PhysicsGrabber>();
            keys = GetComponent<IKeyBindings>();
            if (grabber == null)
            {
                Debug.LogError("AccessibilityHud needs a PhysicsGrabber on the same object.", this);
                enabled = false;
                return;
            }
            grabber.Grabbed += OnGrabbed;
            grabber.Released += OnReleased;
        }

        void Start()
        {
            foreach (var trigger in FindObjectsByType<PuzzleTrigger>(FindObjectsSortMode.None))
            {
                PuzzleTrigger t = trigger;
                Action<bool> handler = on => ShowToast(t.name + (on ? " pressed" : " released"));
                t.StateChanged += handler;
                subscriptions.Add(new KeyValuePair<PuzzleTrigger, Action<bool>>(t, handler));
            }
        }

        void OnDestroy()
        {
            if (grabber != null) { grabber.Grabbed -= OnGrabbed; grabber.Released -= OnReleased; }
            foreach (var pair in subscriptions)
                if (pair.Key != null) pair.Key.StateChanged -= pair.Value;
            subscriptions.Clear();
        }

        void OnGrabbed(Rigidbody body) { hasGrabbed = true; ShowToast("Picked up"); }
        void OnReleased(Rigidbody body) => ShowToast("Released");

        public void ShowToast(string message)
        {
            toast = message;
            toastUntil = Time.unscaledTime + toastSeconds;
        }

        void Update()
        {
            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;

            PromptKind kind = PromptKind.None;
            float maxMass = 0f;

            if (grabber.IsHolding)
            {
                kind = PromptKind.Holding;
            }
            else if (cameraTransform != null &&
                     Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hit,
                         grabber.Reach, ~0, QueryTriggerInteraction.Ignore))
            {
                Rigidbody body = hit.rigidbody;
                Grabbable grabbable = body != null && !body.isKinematic ? body.GetComponent<Grabbable>() : null;
                if (grabbable != null) maxMass = grabbable.MaxCarryMass;
                kind = HudText.Classify(false, grabbable != null, grabbable != null ? body.mass : 0f, maxMass);
            }

            string grabKey = keys != null ? HudText.KeyLabel(keys.GetBinding(BindingNames.Grab)) : "E";
            CurrentPrompt = HudText.Prompt(kind, grabKey, HudText.ThrowKeyLabel, maxMass);
            string jumpKey = keys != null ? HudText.KeyLabel(keys.GetBinding(BindingNames.Jump)) : "Space";
            ControlsHint = HudText.ControlsHint(jumpKey, grabKey);
        }

        void OnGUI()
        {
            if (style == null)
                style = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = false };
            style.fontSize = Mathf.RoundToInt(20f * textScale);
            style.normal.textColor = AccessibilityPalette.Text;

            DrawCrosshair();
            if (ControlsHintVisible && ControlsHint.Length > 0) DrawPanel(ControlsHint, 20f, 0.8f);

            float y = Screen.height - 120f * textScale;
            string message = CurrentToast;
            if (message.Length > 0) { DrawPanel(message, y - 60f * textScale); }
            if (CurrentPrompt.Length > 0) DrawPanel(CurrentPrompt, y);
        }

        void DrawCrosshair()
        {
            float cx = Screen.width * 0.5f, cy = Screen.height * 0.5f;
            float arm = crosshairSize, core = 2f, outline = 4f;
            GUI.color = AccessibilityPalette.CrosshairOutline;
            GUI.DrawTexture(new Rect(cx - arm - 1f, cy - outline * 0.5f, arm * 2f + 2f, outline), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(cx - outline * 0.5f, cy - arm - 1f, outline, arm * 2f + 2f), Texture2D.whiteTexture);
            GUI.color = AccessibilityPalette.CrosshairCore;
            GUI.DrawTexture(new Rect(cx - arm, cy - core * 0.5f, arm * 2f, core), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(cx - core * 0.5f, cy - arm, core, arm * 2f), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        void DrawPanel(string text, float y, float sizeFactor = 1f)
        {
            style.fontSize = Mathf.RoundToInt(20f * textScale * sizeFactor);
            Vector2 size = style.CalcSize(new GUIContent(text));
            float pad = 14f * textScale;
            var rect = new Rect((Screen.width - size.x) * 0.5f - pad, y, size.x + pad * 2f, size.y + pad);
            GUI.color = AccessibilityPalette.Panel;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(rect, text, style);
            style.fontSize = Mathf.RoundToInt(20f * textScale);
        }
    }
}
