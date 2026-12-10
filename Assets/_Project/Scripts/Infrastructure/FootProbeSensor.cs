using Platform.Domain;
using UnityEngine;

namespace Platform.Infrastructure
{
    /// <summary>
    /// The ray that goes down from the feet. Domain's FootProbe decides if it counts as "on top".
    /// The platform has already moved in this step, so the surface is compared where it was before moving:
    /// that is where the feet really were resting.
    /// </summary>
    public class FootProbeSensor : MonoBehaviour
    {
        /// <summary>Extra reach so a platform that has just moved up or down is still found.</summary>
        private const float MovementMargin = 0.3f;

        [SerializeField] private CharacterController body;
        [SerializeField] private LayerMask mask = ~0;

        /// <summary>The platform found under the feet, or null.</summary>
        public IPlatformMotion Platform { get; private set; }
        public bool OnPlatform { get { return Platform != null; } }

        /// <summary>Where the ray starts and how far it reaches (for the debug layer).</summary>
        public Vector3 RayOrigin { get; private set; }
        public float RayReach { get; private set; }

        /// <summary>The point under the character where the feet are, and the ray length that decides "on top".</summary>
        public Vector3 FeetPoint { get; private set; }
        public float RayLength { get; private set; }

        /// <summary>Where the feet are relative to the body's position (so the layers can follow the smoothed body).</summary>
        public Vector3 FeetOffset { get; private set; }

        /// <param name="sink">How far the surface may have got into the feet and still count (a stuck character).</param>
        public void Probe(float rayLength, float sink = 0f)
        {
            Platform = null;
            Bounds bounds = body.bounds;
            float feetY = bounds.min.y;
            FeetPoint = new Vector3(bounds.center.x, feetY, bounds.center.z);
            RayLength = rayLength;
            FeetOffset = FeetPoint - body.transform.position;
            // Start at the centre of the body (inside its own collider, which the ray ignores).
            RayOrigin = bounds.center;
            RayReach = (bounds.center.y - feetY) + rayLength + MovementMargin;

            if (!Physics.Raycast(RayOrigin, Vector3.down, out RaycastHit hit, RayReach, mask, QueryTriggerInteraction.Ignore))
                return;
            IPlatformMotion platform = hit.collider.GetComponentInParent<IPlatformMotion>();
            if (platform == null) return;

            float surfaceBefore = hit.point.y - platform.Displacement.y;
            if (FootProbe.IsOnTop(feetY + sink, surfaceBefore, rayLength + sink)) Platform = platform;
        }
    }
}
