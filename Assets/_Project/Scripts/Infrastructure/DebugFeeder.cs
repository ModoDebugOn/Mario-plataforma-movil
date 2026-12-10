using Platform.Domain;
using Platform.Presentation;
using UnityEngine;

namespace Platform.Infrastructure
{
    /// <summary>
    /// Feeds the four debug layers every frame with simple data (points and vectors in Unity's own types).
    /// The views do not know the platforms, the sensor or the use cases. It works with whatever platform the
    /// character is standing on, and keeps showing the last one while the character is in the air near it.
    /// </summary>
    public class DebugFeeder : MonoBehaviour
    {
        private const float ArrowLift = 0.08f;
        /// <summary>
        /// The layers are drawn this far in front of the plane the character lives in (towards the side camera), so the
        /// body and the platform slabs do not hide them.
        /// </summary>
        private const float FrontOffset = 1.25f;
        private static readonly Vector3 Front = new Vector3(FrontOffset, 0f, 0f);
        [Tooltip("The last platform keeps its arrows while the character is closer than this (metres).")]
        [SerializeField] private float showDistance = 25f;

        [SerializeField] private CarryController controller;
        [SerializeField] private FootProbeSensor sensor;
        [SerializeField] private PlayerMover player;
        [Tooltip("A point stuck to the last platform stood on, for the trail layer.")]
        [SerializeField] private Transform anchor;

        [SerializeField] private FootRayView footRay;
        [SerializeField] private PlatformVelocityView platformVelocity;
        [SerializeField] private CarriedView carried;
        [SerializeField] private TrailView trail;

        private IPlatformMotion _platform;

        private void OnEnable() { SceneRestart.Raised += OnRestarted; }

        private void OnDisable() { SceneRestart.Raised -= OnRestarted; }

        private void OnRestarted() { trail.Clear(); }

        private void LateUpdate()
        {
            // The body is drawn smoothed between steps, so the layers follow the smoothed body, not the last step.
            Vector3 feet = player.Position + sensor.FeetOffset;
            TrackPlatform(feet);

            // Layer 4: the ray, as long as the rule says (it is short on purpose), and the platform it found.
            IPlatformMotion under = sensor.Platform;
            Vector3[] outline = under != null ? PlatformOutline.Outline(under.Shape) : null;
            footRay.Show(feet + Front, feet + Front + Vector3.down * sensor.RayLength, under != null, outline);

            // Layer 5: the platform's velocity under the feet and at four points of its surface.
            ShowPlatformVelocity(feet);

            // Layer 6: the character's velocity split in its own part and what the platform gives.
            carried.Show(player.Position + Front, player.OwnVelocity, controller.Presenter.Last.CarriedVelocity.ToUnity());

            // Layer 7: where the character and the platform point it started on have been.
            trail.Show(feet + Front, anchor.position + Front);
        }

        // The anchor hangs from the last platform stood on; on a new one it starts again under the feet.
        private void TrackPlatform(Vector3 feet)
        {
            IPlatformMotion current = sensor.Platform;
            if (current != null && !ReferenceEquals(current, _platform))
            {
                _platform = current;
                anchor.SetParent(current.Transform, true);
                anchor.position = feet;
                trail.Clear();
            }
            if (_platform == null) anchor.position = feet;
        }

        private void ShowPlatformVelocity(Vector3 feet)
        {
            bool near = _platform != null && Vector3.Distance(player.Position, _platform.Transform.position) < showDistance;
            if (!near)
            {
                platformVelocity.Show(new Vector3[0], new Vector3[0]);
                return;
            }

            // One arrow under the feet. The other points only appear if the platform moves differently there (a turning
            // one); on a platform that just slides they would all be the same arrow again, on top of the outline.
            Vector3 footOrigin = feet + Front + Vector3.up * ArrowLift;
            Vector3 footVelocity = sensor.Platform == null ? Vector3.zero : VelocityAt(footOrigin - Front);
            // It starts at the edge of the body, in the direction the platform goes, so the character does not hide it.
            Vector3 flat = new Vector3(0f, 0f, footVelocity.z);
            if (flat.sqrMagnitude > 0.0025f) footOrigin += flat.normalized * 0.6f;

            Vector3[] samples = PlatformOutline.SamplePoints(_platform.Shape);
            var origins = new System.Collections.Generic.List<Vector3> { footOrigin };
            var velocities = new System.Collections.Generic.List<Vector3> { footVelocity };
            var extraOrigins = new Vector3[samples.Length];
            var extraVelocities = new Vector3[samples.Length];
            bool differs = false;
            for (int i = 0; i < samples.Length; i++)
            {
                // Along the top face, a little above it, so it does not lie on the outline of layer 4.
                Vector3 point = samples[i] + Vector3.up * ArrowLift;
                extraOrigins[i] = point + Front;
                extraVelocities[i] = VelocityAt(point);
                if ((extraVelocities[i] - footVelocity).sqrMagnitude > 0.05f) differs = true;
            }
            if (differs)
            {
                origins.AddRange(extraOrigins);
                velocities.AddRange(extraVelocities);
            }
            platformVelocity.Show(origins.ToArray(), velocities.ToArray());
        }

        // Velocity of the platform at a point, from how much it moved and turned in the last step.
        private Vector3 VelocityAt(Vector3 point)
        {
            float dt = Time.fixedDeltaTime;
            if (dt <= 0f) return Vector3.zero;
            Vector3 moved = RotatingPlatform.PointDisplacement(point.ToNumerics(), _platform.CenterBefore.ToNumerics(),
                _platform.Displacement.ToNumerics(), _platform.TurnDelta).ToUnity();
            return moved / dt + _platform.SurfaceVelocity;
        }
    }
}
