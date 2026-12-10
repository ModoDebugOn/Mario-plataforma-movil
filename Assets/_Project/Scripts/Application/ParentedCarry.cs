using System.Numerics;
using Platform.Domain;

namespace Platform.Application
{
    /// <summary>
    /// F3: the character hangs from the platform. It goes wherever the platform goes, and also turns with it.
    /// A conveyor belt's surface slides but the platform itself does not move, so the character is not carried.
    /// </summary>
    public class ParentedCarry : ICarryUseCase
    {
        public CarryMode Mode => CarryMode.Parented;

        public CarryResult Advance(CarryFrame frame)
        {
            if (!frame.OnPlatform || frame.DeltaTime <= 0f) return default;
            Vector3 move = RotatingPlatform.PointDisplacement(
                frame.CharacterPosition, frame.PlatformCenter, frame.PlatformDisplacement, frame.PlatformTurnDelta);
            return new CarryResult { Displacement = move, TurnDelta = frame.PlatformTurnDelta, CarriedVelocity = move / frame.DeltaTime };
        }

        public void Reset() { }
    }
}
