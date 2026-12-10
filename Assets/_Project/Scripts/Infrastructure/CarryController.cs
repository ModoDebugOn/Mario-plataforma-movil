using Platform.Application;
using Platform.Domain;
using Platform.Presentation;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Platform.Infrastructure
{
    /// <summary>
    /// The glue. Each physics step: look under the feet, build the frame, ask the session what the platform does,
    /// and hand the result to the player. Also reads F1-F4 and J.
    /// </summary>
    public class CarryController : MonoBehaviour
    {
        [SerializeField] private PlayerMover player;
        [SerializeField] private FootProbeSensor sensor;
        [SerializeField] private HudView hud;

        [SerializeField] private DebugLayers layers;

        /// <summary>Extra reach, in metres, for a character stuck to a platform that rocks (F3).</summary>
        private const float StuckReach = 0.4f;

        private CarriedView _carriedView;
        private IPlatformMotion _stuckTo;
        private PlatformSettings _settings;
        private CarrySession _session;

        public PlatformSettings Settings { get { return _settings; } }
        public PlatformPresenter Presenter { get; private set; }

        public void SetMode(CarryMode mode) { _session.SetMode(mode); }

        public void SetKeepVelocityOnJump(bool keep) { _session.SetKeepVelocityOnJump(keep); }

        private void Awake()
        {
            _settings = new PlatformSettings();
            Presenter = new PlatformPresenter(hud);
            _session = new CarrySession(_settings, Presenter);
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;
            if (keyboard.f1Key.wasPressedThisFrame) _session.SetMode(CarryMode.None);
            if (keyboard.f2Key.wasPressedThisFrame) _session.SetMode(CarryMode.Friction);
            if (keyboard.f3Key.wasPressedThisFrame) _session.SetMode(CarryMode.Parented);
            if (keyboard.f4Key.wasPressedThisFrame) _session.SetMode(CarryMode.InheritedDisplacement);
            if (keyboard.jKey.wasPressedThisFrame) _session.SetKeepVelocityOnJump(!_settings.KeepVelocityOnJump);

            if (layers == null) return;
            if (keyboard.digit4Key.wasPressedThisFrame) layers.Toggle(0);
            if (keyboard.digit5Key.wasPressedThisFrame) layers.Toggle(1);
            if (keyboard.digit6Key.wasPressedThisFrame) layers.Toggle(2);
            if (keyboard.digit7Key.wasPressedThisFrame) layers.Toggle(3);
            if (keyboard.tabKey.wasPressedThisFrame) layers.ToggleAll();
            if (keyboard.digit8Key.wasPressedThisFrame)
            {
                // The sum arrow of layer 6 (off by default). The view sits under an inactive layer, so look for it including those.
                if (_carriedView == null) _carriedView = FindFirstObjectByType<CarriedView>(FindObjectsInactive.Include);
                if (_carriedView != null) _carriedView.ToggleTotal();
            }
        }

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            sensor.Probe(_settings.FootRayLength);
            // F3 makes the character part of the platform: on a rocking one the upright capsule drifts a few
            // centimetres off the slope, and that must not let go of it. Only jumping (or walking off) does.
            if (sensor.Platform == null && _stuckTo != null) sensor.Probe(_settings.FootRayLength + StuckReach, StuckReach);
            IPlatformMotion platform = sensor.Platform;
            var rocking = platform as MovingPlatform;
            _stuckTo = _session.Mode == CarryMode.Parented && rocking != null && rocking.TurnDegreesPerSecond > 0f
                ? platform
                : null;
            var trigger = platform as IStepTrigger;
            if (trigger != null) trigger.Press();

            var frame = new CarryFrame
            {
                CharacterPosition = player.Position.ToNumerics(),
                PlatformCenter = (platform != null ? platform.CenterBefore : player.Position).ToNumerics(),
                PlatformDisplacement = (platform != null ? platform.Displacement : Vector3.zero).ToNumerics(),
                PlatformTurnDelta = platform != null ? platform.TurnDelta : 0f,
                SurfaceVelocity = (platform != null ? platform.SurfaceVelocity : Vector3.zero).ToNumerics(),
                OnPlatform = platform != null,
                DeltaTime = dt
            };
            CarryResult result = _session.Advance(frame);

            if (player.ConsumeJump())
            {
                player.Jump(_session.Jump().ToUnity());
                _stuckTo = null;
            }
            // The character leans with the platform only if the mode ties it to it (F3) and it is on one.
            bool holdTilt = platform != null && _session.Mode == CarryMode.Parented;
            player.Step(dt, result.Displacement.ToUnity(), result.TurnDelta, holdTilt);
        }
    }
}
