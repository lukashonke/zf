using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Assets._ProjectGama.Scripts.Mono.UI
{
    /// <summary>
    /// Applies the phone UI profile (<see cref="UiProfile"/>) to a scene's screen-space canvases: their scale (0.8 dp per
    /// canvas unit), the EventSystem's drag threshold and, on the level HUD, the phone layout (<see cref="PhoneHudLayout"/>).
    /// Everything it changes it records first and puts back when the profile goes back to desktop, so a desktop player
    /// never sees a difference. Added to every scene when it loads; the layout is code, not prefab or scene data, because
    /// the levels override hundreds of HUD values on their MapEditor prefab instances.
    /// </summary>
    public class PhoneUi : MonoBehaviour
    {
        /// <summary>A finger moving less than this (millimetres) is still a tap for the HUD (scroll views, buttons).</summary>
        private const float DragThresholdMillimetres = 2.5f;

        /// <summary>Canvases the profile leaves alone: the touch toolbar scales itself, Quantum Console is a developer tool.</summary>
        private static readonly HashSet<string> Exempt = new HashSet<string> { "TouchToolbar", "Quantum Console" };

        private readonly Dictionary<CanvasScaler, ScalerState> scalers = new Dictionary<CanvasScaler, ScalerState>();
        private readonly RectRecorder recorder = new RectRecorder();
        private PhoneHudLayout hud;
        private EventSystem eventSystem;
        private int desktopDragThreshold;
        private bool applied;
        private Rect appliedSafeArea;
        private Vector2Int appliedScreen;
        private float appliedScale;

        public static PhoneUi ForScene(Scene scene)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                var phoneUi = root.GetComponent<PhoneUi>();
                if (phoneUi != null) return phoneUi;
            }

            return null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            for (var i = 0; i < SceneManager.sceneCount; i++)
            {
                Attach(SceneManager.GetSceneAt(i));
            }
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => Attach(scene);

        private static void Attach(Scene scene)
        {
            if (!scene.isLoaded || ForScene(scene) != null) return;

            // A level keeps everything under its System root; other scenes (the menu) get a root object of their own.
            GameObject host = null;
            if (Gamesystem.Instance != null && Gamesystem.Instance.gameObject.scene == scene)
            {
                host = Gamesystem.Instance.transform.root.gameObject;
            }

            if (host == null)
            {
                var hasCanvas = false;
                foreach (var root in scene.GetRootGameObjects())
                {
                    if (root.GetComponentInChildren<Canvas>(true) != null)
                    {
                        hasCanvas = true;
                        break;
                    }
                }

                if (!hasCanvas) return;
                host = new GameObject("PhoneUi");
                SceneManager.MoveGameObjectToScene(host, scene);
            }

            host.AddComponent<PhoneUi>();
        }

        private void OnEnable() => UiProfile.Changed += Reapply;

        private void OnDisable() => UiProfile.Changed -= Reapply;

        private void Start() => Reapply();

        private void LateUpdate()
        {
            if (!applied) return;

            var screen = new Vector2Int(Screen.width, Screen.height);
            if (screen != appliedScreen || UiProfile.SafeArea != appliedSafeArea || !Mathf.Approximately(UiProfile.Scale, appliedScale))
            {
                Reapply();
                return;
            }

            hud?.Update();
        }

        /// <summary>Puts the desktop UI back, then applies the phone profile again if it is on.</summary>
        public void Reapply()
        {
            Restore();
            if (!UiProfile.IsPhone) return;

            applied = true;
            appliedScreen = new Vector2Int(Screen.width, Screen.height);
            appliedSafeArea = UiProfile.SafeArea;
            appliedScale = UiProfile.Scale;

            foreach (var root in gameObject.scene.GetRootGameObjects())
            {
                foreach (var scaler in root.GetComponentsInChildren<CanvasScaler>(true))
                {
                    var canvas = scaler.GetComponent<Canvas>();
                    if (canvas == null || !canvas.isRootCanvas || canvas.renderMode == RenderMode.WorldSpace) continue;
                    if (Exempt.Contains(canvas.name)) continue;
                    scalers[scaler] = ScalerState.Of(scaler);
                    scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
                    scaler.scaleFactor = UiProfile.Scale;
                }
            }

            eventSystem = EventSystem.current;
            if (eventSystem != null)
            {
                desktopDragThreshold = eventSystem.pixelDragThreshold;
                eventSystem.pixelDragThreshold = Mathf.Max(desktopDragThreshold, Mathf.RoundToInt(DragThresholdMillimetres / 25.4f * UiProfile.Dpi));
            }

            var editorUi = FindRoot("EditorUI");
            if (editorUi != null)
            {
                Canvas.ForceUpdateCanvases();
                hud = new PhoneHudLayout((RectTransform) editorUi.transform, recorder);
                hud.Apply();
            }
        }

        private void Restore()
        {
            if (!applied) return;
            applied = false;

            hud?.Restore();
            hud = null;
            recorder.RestoreAll();

            foreach (var pair in scalers)
            {
                if (pair.Key != null) pair.Value.ApplyTo(pair.Key);
            }

            scalers.Clear();

            if (eventSystem != null) eventSystem.pixelDragThreshold = desktopDragThreshold;
            eventSystem = null;
        }

        private GameObject FindRoot(string name)
        {
            foreach (var root in gameObject.scene.GetRootGameObjects())
            {
                foreach (var canvas in root.GetComponentsInChildren<Canvas>(true))
                {
                    if (canvas.isRootCanvas && canvas.name == name) return canvas.gameObject;
                }
            }

            return null;
        }

        private void OnDestroy() => Restore();

        private struct ScalerState
        {
            private CanvasScaler.ScaleMode mode;
            private float scaleFactor;

            public static ScalerState Of(CanvasScaler scaler) => new ScalerState { mode = scaler.uiScaleMode, scaleFactor = scaler.scaleFactor };

            public void ApplyTo(CanvasScaler scaler)
            {
                scaler.uiScaleMode = mode;
                scaler.scaleFactor = scaleFactor;
            }
        }
    }

    /// <summary>Remembers the desktop values of everything the phone layout changes, so they can be put back.</summary>
    public class RectRecorder
    {
        private readonly Dictionary<RectTransform, RectState> rects = new Dictionary<RectTransform, RectState>();
        private readonly Dictionary<GameObject, bool> actives = new Dictionary<GameObject, bool>();
        private readonly List<System.Action> restores = new List<System.Action>();

        public void Record(RectTransform rect)
        {
            if (rect != null && !rects.ContainsKey(rect)) rects[rect] = RectState.Of(rect);
        }

        public void RecordActive(GameObject go)
        {
            if (go != null && !actives.ContainsKey(go)) actives[go] = go.activeSelf;
        }

        /// <summary>Any other change: the action that undoes it.</summary>
        public void OnRestore(System.Action undo) => restores.Add(undo);

        public void RestoreAll()
        {
            for (var i = restores.Count - 1; i >= 0; i--)
            {
                restores[i]();
            }

            foreach (var pair in rects)
            {
                if (pair.Key != null) pair.Value.ApplyTo(pair.Key);
            }

            foreach (var pair in actives)
            {
                if (pair.Key != null) pair.Key.SetActive(pair.Value);
            }

            restores.Clear();
            rects.Clear();
            actives.Clear();
        }

        private struct RectState
        {
            private Vector2 anchorMin, anchorMax, pivot, anchoredPosition, sizeDelta;
            private Vector3 localScale;

            public static RectState Of(RectTransform r) => new RectState
            {
                anchorMin = r.anchorMin, anchorMax = r.anchorMax, pivot = r.pivot,
                anchoredPosition = r.anchoredPosition, sizeDelta = r.sizeDelta, localScale = r.localScale,
            };

            public void ApplyTo(RectTransform r)
            {
                r.anchorMin = anchorMin;
                r.anchorMax = anchorMax;
                r.pivot = pivot;
                r.anchoredPosition = anchoredPosition;
                r.sizeDelta = sizeDelta;
                r.localScale = localScale;
            }
        }
    }
}
