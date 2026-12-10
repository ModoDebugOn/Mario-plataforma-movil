using System.Numerics;

namespace Platform.Application
{
    /// <summary>Simple data for the views: nothing from Domain crosses out.</summary>
    public struct CarryState
    {
        public CarryMode Mode;
        public bool OnPlatform;
        /// <summary>Velocity of the platform at the character's feet.</summary>
        public Vector3 PlatformVelocity;
        /// <summary>Part of the character's velocity that comes from the platform.</summary>
        public Vector3 CarriedVelocity;
        /// <summary>How fast the platform turns the character, in degrees per second (0 if it does not).</summary>
        public float TurnSpeed;
        public float DistanceToCenter;
        public bool KeepVelocityOnJump;
    }
}
