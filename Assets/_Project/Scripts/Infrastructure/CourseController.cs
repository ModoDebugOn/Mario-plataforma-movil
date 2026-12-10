using System.Collections.Generic;
using System.Globalization;
using Platform.Presentation;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Platform.Infrastructure
{
    /// <summary>
    /// Controls of the Course scene: back to the start (R or falling), speed of all the platforms (- / +),
    /// slow motion and hiding the text.
    /// </summary>
    public class CourseController : MonoBehaviour
    {
        private const float SlowMotion = 0.25f;
        private static readonly CultureInfo Es = CultureInfo.GetCultureInfo("es-ES");
        private static readonly float[] SpeedSteps = { 0.5f, 1f, 1.5f, 2f, 3f };
        private const string Controls =
            "WASD mover · Espacio saltar · F1-F4 modo · J conservar velocidad al saltar · − / + velocidad de las plataformas · R volver a la salida · M cámara lenta · H ocultar texto";

        [SerializeField] private PlayerMover player;
        [SerializeField] private FootProbeSensor sensor;
        [SerializeField] private HudView hud;
        [Tooltip("Below this height the character has fallen out of the course.")]
        [SerializeField] private float voidHeight = -15f;

        private IPlatformMotion[] _platforms;
        private MovingPlatform[] _moving;
        private float[] _movingSpeed;
        private float[] _movingTurn;
        private ConveyorSurface[] _belts;
        private float[] _beltSpeed;
        private int _speedStep = 1;
        private string _label = "ninguna";

        private float SpeedScale { get { return SpeedSteps[_speedStep]; } }

        private void Start()
        {
            hud.SetControls(Controls);

            var all = new List<IPlatformMotion>();
            var moving = new List<MovingPlatform>();
            var belts = new List<ConveyorSurface>();
            foreach (MonoBehaviour behaviour in FindObjectsByType<MonoBehaviour>())
            {
                var platform = behaviour as IPlatformMotion;
                if (platform != null) all.Add(platform);
                if (behaviour is MovingPlatform) moving.Add((MovingPlatform)behaviour);
                if (behaviour is ConveyorSurface) belts.Add((ConveyorSurface)behaviour);
            }
            _platforms = all.ToArray();
            _moving = moving.ToArray();
            _belts = belts.ToArray();

            // What each platform does at normal speed; the scale multiplies these.
            _movingSpeed = new float[_moving.Length];
            _movingTurn = new float[_moving.Length];
            for (int i = 0; i < _moving.Length; i++)
            {
                _movingSpeed[i] = _moving[i].Speed;
                _movingTurn[i] = _moving[i].TurnDegreesPerSecond;
            }
            _beltSpeed = new float[_belts.Length];
            for (int i = 0; i < _belts.Length; i++) _beltSpeed[i] = _belts[i].Speed;

            ShowLabel();
        }

        private void Update()
        {
            if (sensor.Platform != null && sensor.Platform.Label != _label)
            {
                _label = sensor.Platform.Label;
                ShowLabel();
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                // Spanish layout: "-" and "+" are on other physical keys, so several are accepted.
                if (keyboard.minusKey.wasPressedThisFrame || keyboard.numpadMinusKey.wasPressedThisFrame || keyboard.slashKey.wasPressedThisFrame)
                    ChangeSpeed(-1);
                if (keyboard.equalsKey.wasPressedThisFrame || keyboard.numpadPlusKey.wasPressedThisFrame || keyboard.rightBracketKey.wasPressedThisFrame)
                    ChangeSpeed(1);

                if (keyboard.rKey.wasPressedThisFrame) Restart();
                if (keyboard.mKey.wasPressedThisFrame)
                    Time.timeScale = Mathf.Approximately(Time.timeScale, 1f) ? SlowMotion : 1f;
                if (keyboard.hKey.wasPressedThisFrame) hud.ToggleVisible();
            }
            if (player.Position.y < voidHeight) Restart();
        }

        private void ChangeSpeed(int direction)
        {
            _speedStep = Mathf.Clamp(_speedStep + direction, 0, SpeedSteps.Length - 1);
            for (int i = 0; i < _moving.Length; i++)
            {
                _moving[i].Speed = _movingSpeed[i] * SpeedScale;
                _moving[i].TurnDegreesPerSecond = _movingTurn[i] * SpeedScale;
            }
            for (int i = 0; i < _belts.Length; i++) _belts[i].Speed = _beltSpeed[i] * SpeedScale;
            ShowLabel();
        }

        private void ShowLabel()
        {
            hud.SetPlatformType(_label + " · velocidad ×" + SpeedScale.ToString("0.0", Es));
        }

        private void Restart()
        {
            foreach (IPlatformMotion platform in _platforms) platform.ResetToStart();
            player.ResetToStart();
            SceneRestart.Raise();
        }

        private void OnDisable() { Time.timeScale = 1f; }
    }
}
