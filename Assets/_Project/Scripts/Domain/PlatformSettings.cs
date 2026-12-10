namespace Platform.Domain
{
    /// <summary>Adjustable values of the demo (ours, not from any game).</summary>
    public class PlatformSettings
    {
        /// <summary>Length of the ray that goes down from the feet, in metres.</summary>
        public float FootRayLength { get; set; } = 0.1f;

        /// <summary>How fast friction can speed the character up to the platform's speed, in m/s².</summary>
        public float FrictionAcceleration { get; set; } = 40f;

        /// <summary>Platform speed (m/s) up to which friction grips fully.</summary>
        public float FrictionFullGripSpeed { get; set; } = 2f;

        /// <summary>Platform speed (m/s) from which friction does not grip at all.</summary>
        public float FrictionNoGripSpeed { get; set; } = 4.5f;

        /// <summary>When jumping, keep the platform's speed (true) or lose it (false).</summary>
        public bool KeepVelocityOnJump { get; set; } = true;
    }
}
