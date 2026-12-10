using System.Numerics;

namespace Platform.Domain
{
    /// <summary>What the character keeps of the platform's speed when it jumps.</summary>
    public static class JumpCarry
    {
        public static Vector3 Resolve(Vector3 platformVelocity, bool keepVelocity)
        {
            return keepVelocity ? platformVelocity : Vector3.Zero;
        }
    }
}
