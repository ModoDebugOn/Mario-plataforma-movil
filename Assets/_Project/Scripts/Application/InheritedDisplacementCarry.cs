using System.Numerics;
using Platform.Domain;

namespace Platform.Application
{
    /// <summary>F4: each frame the character gets what the platform moved under its feet. No turn, no side effects.</summary>
    public class InheritedDisplacementCarry : ICarryUseCase
    {
        public CarryMode Mode => CarryMode.InheritedDisplacement;

        public CarryResult Advance(CarryFrame frame)
        {
            if (!frame.OnPlatform || frame.DeltaTime <= 0f) return default;
            // What moved under the feet: the platform's displacement plus what its surface slid (a conveyor belt).
            Vector3 move = RotatingPlatform.PointDisplacement(
                frame.CharacterPosition, frame.PlatformCenter, frame.PlatformDisplacement, frame.PlatformTurnDelta)
                + frame.SurfaceVelocity * frame.DeltaTime;
            return new CarryResult { Displacement = move, CarriedVelocity = move / frame.DeltaTime };
        }

        public void Reset() { }
    }
}
