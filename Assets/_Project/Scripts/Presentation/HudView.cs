using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace Platform.Presentation
{
    /// <summary>Passive view: the on-screen text. It receives simple data and draws it.</summary>
    public class HudView : MonoBehaviour
    {
        private static readonly CultureInfo Es = CultureInfo.GetCultureInfo("es-ES");
        private const string Controls =
            "WASD mover · Espacio saltar · F1-F4 modo · J conservar velocidad al saltar · T tipo de plataforma · − / + velocidad · R repetir · M cámara lenta · H ocultar texto";

        private GameObject _root;
        private Text _info;

        private void Awake()
        {
            _root = new GameObject("HudCanvas");
            _root.transform.SetParent(transform, false);
            var canvas = _root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = _root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            _info = CreateText("Info", TextAnchor.UpperLeft, new Vector2(0f, 1f), new Vector2(30, -30), 34);
            _controls = CreateText("Controles", TextAnchor.LowerLeft, new Vector2(0f, 0f), new Vector2(30, 30), 24);
            _controls.text = Controls;
        }

        private Text CreateText(string name, TextAnchor anchor, Vector2 corner, Vector2 offset, int size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_root.transform, false);
            var text = go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size;
            text.alignment = anchor;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            go.AddComponent<Shadow>().effectDistance = new Vector2(2, -2);
            var rect = text.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = corner;
            rect.anchoredPosition = offset;
            rect.sizeDelta = new Vector2(1600, 200);
            return text;
        }

        private string _platformType = "";
        private Text _controls;

        /// <summary>Replace the line of controls (each scene has its own keys).</summary>
        public void SetControls(string text) { _controls.text = text; }

        /// <summary>Name of the kind of platform being shown (set by the scene controller).</summary>
        public void SetPlatformType(string name) { _platformType = name; }

        public void Show(string mode, bool onPlatform, float platformSpeed, float carriedSpeed, float turnSpeed, float distanceToCenter, bool keepJump)
        {
            _info.text =
                "Plataforma: " + _platformType + "\n" +
                "Modo: " + mode + "\n" +
                "Encima de la plataforma: " + (onPlatform ? "sí" : "no") + "\n" +
                "Velocidad de la plataforma: " + platformSpeed.ToString("0.0", Es) + " m/s · Te mueve: " + carriedSpeed.ToString("0.0", Es) + " m/s\n" +
                "Te gira: " + (Mathf.Abs(turnSpeed) < 0.5f ? "no" : turnSpeed.ToString("0", Es) + " °/s") + "\n" +
                "Distancia al centro: " + distanceToCenter.ToString("0.0", Es) + " m\n" +
                "Conservar velocidad al saltar (J): " + (keepJump ? "sí" : "no");
        }

        public void ToggleVisible() { _root.SetActive(!_root.activeSelf); }
    }
}
