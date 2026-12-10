using System.Numerics;
using Platform.Domain;

namespace Platform.Application
{
    /// <summary>F2: friction. Only pulls horizontally and fails when the platform is too fast; the vertical part is contact.</summary>
    public class FrictionCarry : ICarryUseCase
    {
        private readonly FrictionDrag _drag;
        private Vector3 _carried;

        public FrictionCarry(PlatformSettings settings) { _drag = new FrictionDrag(settings); }

        public CarryMode Mode => CarryMode.Friction;

        public CarryResult Advance(CarryFrame frame)
        {
            if (!frame.OnPlatform || frame.DeltaTime <= 0f)
            {
                _carried = Vector3.Zero;
                return default;
            }
            Vector3 pointMove = RotatingPlatform.PointDisplacement(
                frame.CharacterPosition, frame.PlatformCenter, frame.PlatformDisplacement, frame.PlatformTurnDelta);
            // Friction follows the surface, so a conveyor belt counts too.
            _carried = _drag.Advance(_carried, pointMove / frame.DeltaTime + frame.SurfaceVelocity, frame.DeltaTime);
            return new CarryResult { Displacement = _carried * frame.DeltaTime, CarriedVelocity = _carried };
        }

        public void Reset() { _carried = Vector3.Zero; }
    }
}
