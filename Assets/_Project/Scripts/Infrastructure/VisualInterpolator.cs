using UnityEngine;

namespace Platform.Infrastructure
{
    /// <summary>
    /// Smooths what is drawn. The character and the platforms move in fixed 60 Hz steps (FixedUpdate), but the screen
    /// is drawn at its own rate, so without this some frames repeat the same position and others jump two steps.
    /// Every frame it draws the object between its last two step poses. Before each step it puts the real pose back,
    /// so the physics and the carry logic never see the smoothed one.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public class VisualInterpolator : MonoBehaviour
    {
        private Vector3 _previousPosition;
        private Vector3 _currentPosition;
        private Quaternion _previousRotation;
        private Quaternion _currentRotation;
        private bool _stepped;
        private bool _smoothedPoseApplied;

        private void OnEnable() { SnapToCurrent(); }

        /// <summary>The object was placed somewhere on purpose (teleport, restart): no smoothing from the old place.</summary>
        public void SnapToCurrent()
        {
            _previousPosition = _currentPosition = transform.position;
            _previousRotation = _currentRotation = transform.rotation;
            _smoothedPoseApplied = false;
            _stepped = false;
        }

        // Runs before every other FixedUpdate (order -200): put the real pose back.
        private void FixedUpdate()
        {
            if (_smoothedPoseApplied)
            {
                transform.SetPositionAndRotation(_currentPosition, _currentRotation);
                Physics.SyncTransforms();
                _smoothedPoseApplied = false;
            }
            _stepped = true;
        }

        // Runs before the camera and the debug layers (order -200 on LateUpdate too).
        private void LateUpdate()
        {
            float alpha = Time.fixedDeltaTime > 0f ? (Time.time - Time.fixedTime) / Time.fixedDeltaTime : 1f;
            Present(alpha);
        }

        /// <summary>Draw the object between its last two step poses (0 = the earlier one, 1 = the latest).</summary>
        public void Present(float alpha)
        {
            if (_stepped)
            {
                // At least one step ran since the last frame: the real pose is the end of the latest one.
                _previousPosition = _currentPosition;
                _previousRotation = _currentRotation;
                _currentPosition = transform.position;
                _currentRotation = transform.rotation;
                _stepped = false;
            }

            alpha = Mathf.Clamp01(alpha);
            transform.SetPositionAndRotation(
                Vector3.Lerp(_previousPosition, _currentPosition, alpha),
                Quaternion.Slerp(_previousRotation, _currentRotation, alpha));
            _smoothedPoseApplied = true;
        }
    }
}
