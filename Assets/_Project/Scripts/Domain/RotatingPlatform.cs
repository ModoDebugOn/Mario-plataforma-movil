using System;
using System.Numerics;

namespace Platform.Domain
{
    /// <summary>
    /// Movement of a point resting on a platform that moves and turns around its centre.
    /// The demo is seen from the side (the course runs along Z, up is Y), so the platform turns around the X axis,
    /// the one that points at the camera: it rocks like a see-saw.
    /// </summary>
    public static class RotatingPlatform
    {
        /// <summary>Linear speed of a point at this distance from the centre (angular speed in degrees per second).</summary>
        public static float SpeedAt(float distanceToCenter, float degreesPerSecond)
        {
            return degreesPerSecond * (float)Math.PI / 180f * distanceToCenter;
        }

        /// <summary>Distance from the point to the platform centre, in the plane the platform turns in (Y and Z).</summary>
        public static float DistanceToCenter(Vector3 point, Vector3 center)
        {
            float dy = point.Y - center.Y, dz = point.Z - center.Z;
            return (float)Math.Sqrt(dy * dy + dz * dz);
        }

        /// <summary>
        /// How far the point is carried in one frame: the platform's own displacement plus the swing caused by its turn.
        /// The turn follows Unity's convention for the X axis: positive sends up (+Y) towards +Z, which seen from the
        /// side camera (+Z to the right) is clockwise.
        /// </summary>
        /// <param name="point">Where the character is, before the move.</param>
        /// <param name="centerBefore">Platform centre, before the move.</param>
        public static Vector3 PointDisplacement(Vector3 point, Vector3 centerBefore, Vector3 centerDisplacement, float turnDeltaDegrees)
        {
            float a = turnDeltaDegrees * (float)Math.PI / 180f;
            float cos = (float)Math.Cos(a), sin = (float)Math.Sin(a);
            Vector3 offset = point - centerBefore;
            Vector3 turned = new Vector3(offset.X, offset.Y * cos - offset.Z * sin, offset.Y * sin + offset.Z * cos);
            return centerDisplacement + (turned - offset);
        }
    }
}
