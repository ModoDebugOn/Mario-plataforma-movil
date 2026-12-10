using System.Numerics;

namespace Platform.Domain
{
    /// <summary>
    /// Our model of friction (F2): the character is pulled towards the platform's horizontal velocity,
    /// but the grip fades as the platform gets faster until it does not hold at all.
    /// </summary>
    public class FrictionDrag
    {
        private readonly PlatformSettings _settings;

        public FrictionDrag(PlatformSettings settings) { _settings = settings; }

        /// <summary>1 = full grip, 0 = none.</summary>
        public float GripAt(float platformSpeed)
        {
            float full = _settings.FrictionFullGripSpeed, none = _settings.FrictionNoGripSpeed;
            if (platformSpeed <= full) return 1f;
            if (platformSpeed >= none) return 0f;
            return (none - platformSpeed) / (none - full);
        }

        /// <summary>New horizontal velocity the platform gives the character after this frame.</summary>
        public Vector3 Advance(Vector3 carried, Vector3 platformVelocity, float deltaTime)
        {
            var target = new Vector3(platformVelocity.X, 0f, platformVelocity.Z);
            float maxChange = _settings.FrictionAcceleration * GripAt(target.Length()) * deltaTime;
            Vector3 diff = target - carried;
            float length = diff.Length();
            if (length <= maxChange) return target;
            return carried + diff / length * maxChange;
        }
    }
}
