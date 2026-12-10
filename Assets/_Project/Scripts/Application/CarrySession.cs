using System.Numerics;
using Platform.Domain;

namespace Platform.Application
{
    /// <summary>Picks the active way of carrying (F1-F4), runs it every frame and handles the jump.</summary>
    public class CarrySession
    {
        private readonly PlatformSettings _settings;
        private readonly IPlatformOutput _output;
        private readonly ICarryUseCase[] _useCases;
        private ICarryUseCase _active;
        private Vector3 _lastPlatformVelocity;
        private bool _wasOnPlatform;

        public CarrySession(PlatformSettings settings, IPlatformOutput output)
        {
            _settings = settings;
            _output = output;
            _useCases = new ICarryUseCase[]
            {
                new NoCarry(), new FrictionCarry(settings), new ParentedCarry(), new InheritedDisplacementCarry()
            };
            _active = _useCases[(int)CarryMode.InheritedDisplacement];
        }

        public CarryMode Mode => _active.Mode;

        public void SetMode(CarryMode mode)
        {
            _active.Reset();
            _active = _useCases[(int)mode];
        }

        /// <summary>The J switch: keep the platform's speed when jumping, or not.</summary>
        public void SetKeepVelocityOnJump(bool keep) { _settings.KeepVelocityOnJump = keep; }

        /// <summary>Call once per frame, after the platform has moved.</summary>
        public CarryResult Advance(CarryFrame frame)
        {
            CarryResult result = _active.Advance(frame);

            Vector3 pointMove = RotatingPlatform.PointDisplacement(
                frame.CharacterPosition, frame.PlatformCenter, frame.PlatformDisplacement, frame.PlatformTurnDelta);
            _lastPlatformVelocity = frame.DeltaTime > 0f ? pointMove / frame.DeltaTime + frame.SurfaceVelocity : Vector3.Zero;
            _wasOnPlatform = frame.OnPlatform;

            _output.Show(new CarryState
            {
                Mode = _active.Mode,
                OnPlatform = frame.OnPlatform,
                PlatformVelocity = _lastPlatformVelocity,
                CarriedVelocity = result.CarriedVelocity,
                TurnSpeed = frame.DeltaTime > 0f ? result.TurnDelta / frame.DeltaTime : 0f,
                DistanceToCenter = RotatingPlatform.DistanceToCenter(frame.CharacterPosition, frame.PlatformCenter),
                KeepVelocityOnJump = _settings.KeepVelocityOnJump
            });
            return result;
        }

        /// <summary>Velocity the character keeps from the platform when it jumps now.</summary>
        public Vector3 Jump()
        {
            if (!_wasOnPlatform) return Vector3.Zero;
            return JumpCarry.Resolve(_lastPlatformVelocity, _settings.KeepVelocityOnJump);
        }
    }
}
