using System.Numerics;

namespace Platform.Application
{
    /// <summary>What happened in one frame, as the outside world reports it.</summary>
    public struct CarryFrame
    {
        public Vector3 CharacterPosition;
        /// <summary>Platform centre before it moved this frame.</summary>
        public Vector3 PlatformCenter;
        public Vector3 PlatformDisplacement;
        /// <summary>How much the platform turned this frame, in degrees (Unity's convention).</summary>
        public float PlatformTurnDelta;
        /// <summary>
        /// Velocity of the platform's surface itself, with the platform standing still (a conveyor belt).
        /// Zero on any other platform.
        /// </summary>
        public Vector3 SurfaceVelocity;
        public bool OnPlatform;
        public float DeltaTime;
    }
}
