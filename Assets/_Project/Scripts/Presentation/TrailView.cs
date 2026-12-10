using System.Collections.Generic;
using UnityEngine;

namespace Platform.Presentation
{
    /// <summary>
    /// Layer 7: the trail of the character (cyan) and of the point of the platform that was under its feet when it
    /// started (magenta), as two solid tubes side by side. If the platform carries the character the two tubes go
    /// together; if not, they separate. A ball marks where each began and a cone where each is now.
    /// It keeps recording even when the layer is hidden.
    /// </summary>
    public class TrailView : MonoBehaviour
    {
        private struct Sample
        {
            public Vector3 Point;
            public float Time;
        }

        [SerializeField] private Color characterColor = new Color(0f, 0.9f, 1f);
        [SerializeField] private Color platformColor = new Color(1f, 0.1f, 0.8f);
        [SerializeField] private float radius = 0.045f;
        [Tooltip("How far apart the two tubes are (metres), so they do not hide each other.")]
        [SerializeField] private float separation = 0.14f;
        [SerializeField] private float seconds = 3f;
        [Tooltip("A new point is recorded only after the trail has moved this far (metres).")]
        [SerializeField] private float minStep = 0.03f;

        private readonly List<Sample> _character = new List<Sample>();
        private readonly List<Sample> _platform = new List<Sample>();
        private readonly List<Vector3> _characterPoints = new List<Vector3>();
        private readonly List<Vector3> _platformPoints = new List<Vector3>();
        private TubeTrail _characterTube;
        private TubeTrail _platformTube;

        public void Show(Vector3 character, Vector3 platformPoint)
        {
            if (_characterTube == null)
            {
                _characterTube = new TubeTrail(transform, characterColor, radius);
                _platformTube = new TubeTrail(transform, platformColor, radius);
            }
            Record(_character, _characterPoints, character);
            Record(_platform, _platformPoints, platformPoint);

            // Both tubes shift across the way the character has gone (seen from the side: one above the other).
            Vector3 side = Vector3.up;
            if (_characterPoints.Count > 1)
            {
                Vector3 way = _characterPoints[_characterPoints.Count - 1] - _characterPoints[0];
                if (way.sqrMagnitude > 0.01f)
                {
                    side = Vector3.Cross(Vector3.right, way.normalized);
                    if (side.y < 0f) side = -side;
                }
            }
            _characterTube.Set(_characterPoints, side, separation * 0.5f);
            _platformTube.Set(_platformPoints, side, -separation * 0.5f);
        }

        /// <summary>Forget the trails (when the scene starts again).</summary>
        public void Clear()
        {
            _character.Clear();
            _platform.Clear();
            _characterPoints.Clear();
            _platformPoints.Clear();
            if (_characterTube != null)
            {
                _characterTube.Hide();
                _platformTube.Hide();
            }
        }

        private void Record(List<Sample> samples, List<Vector3> points, Vector3 point)
        {
            float now = Time.time;
            if (samples.Count == 0 || (samples[samples.Count - 1].Point - point).sqrMagnitude >= minStep * minStep)
                samples.Add(new Sample { Point = point, Time = now });
            int old = 0;
            while (old < samples.Count && now - samples[old].Time > seconds) old++;
            if (old > 0) samples.RemoveRange(0, old);

            points.Clear();
            for (int i = 0; i < samples.Count; i++) points.Add(samples[i].Point);
        }
    }
}
