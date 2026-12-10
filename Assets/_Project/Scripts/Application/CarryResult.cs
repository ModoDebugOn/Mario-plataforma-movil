using System.Numerics;

namespace Platform.Application
{
    /// <summary>What the platform does to the character this frame.</summary>
    public struct CarryResult
    {
        public Vector3 Displacement;
        /// <summary>Turn given to the character, in degrees.</summary>
        public float TurnDelta;
        /// <summary>Velocity the platform is giving the character.</summary>
        public Vector3 CarriedVelocity;
    }
}
