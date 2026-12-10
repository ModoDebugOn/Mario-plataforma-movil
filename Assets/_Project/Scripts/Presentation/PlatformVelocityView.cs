using System.Collections.Generic;
using UnityEngine;

namespace Platform.Presentation
{
    /// <summary>Layer 5: solid arrows with the platform's velocity at one point or several (faster at the edge of a turning one).</summary>
    public class PlatformVelocityView : MonoBehaviour
    {
        [SerializeField] private Color color = new Color(1f, 0.1f, 0.8f);
        [SerializeField] private float shaftRadius = 0.065f;
        [SerializeField] private float headRadius = 0.22f;
        [SerializeField] private float headLength = 0.55f;
        [Tooltip("Metres of arrow for each m/s of velocity.")]
        [SerializeField] private float lengthPerSpeed = 0.6f;

        private readonly List<Arrow3D> _arrows = new List<Arrow3D>();

        /// <summary>One arrow per origin. A zero velocity hides its arrow.</summary>
        public void Show(Vector3[] origins, Vector3[] velocities)
        {
            while (_arrows.Count < origins.Length) _arrows.Add(new Arrow3D(transform, color, shaftRadius, headRadius, headLength));

            for (int i = 0; i < _arrows.Count; i++)
            {
                if (i < origins.Length) _arrows[i].Set(origins[i], velocities[i] * lengthPerSpeed);
                else _arrows[i].Hide();
            }
        }
    }
}
