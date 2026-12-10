using UnityEngine;

namespace Platform.Infrastructure
{
    /// <summary>
    /// What anything the character can stand on tells us about how it moved in this physics step.
    /// Moving, falling and conveyor platforms all implement it, so the sensor and the controller do not care which is which.
    /// </summary>
    public interface IPlatformMotion
    {
        /// <summary>The object that moves (the one the character's anchor hangs from).</summary>
        Transform Transform { get; }

        /// <summary>The collider that is the walkable surface (used to outline it).</summary>
        Collider Shape { get; }

        /// <summary>Name of the kind of platform, in Spanish, for the on-screen text.</summary>
        string Label { get; }

        /// <summary>Platform centre before this step's move.</summary>
        Vector3 CenterBefore { get; }

        /// <summary>How much the centre moved in this step.</summary>
        Vector3 Displacement { get; }

        /// <summary>How much it turned in this step, in degrees.</summary>
        float TurnDelta { get; }

        /// <summary>Velocity of its surface with the platform standing still (conveyor belt), zero otherwise.</summary>
        Vector3 SurfaceVelocity { get; }

        /// <summary>Back to how it was at the start of the scene.</summary>
        void ResetToStart();
    }

    /// <summary>A platform that reacts when the character is standing on it (the ones that fall).</summary>
    public interface IStepTrigger
    {
        /// <summary>Called every step while the character is on top.</summary>
        void Press();
    }
}
