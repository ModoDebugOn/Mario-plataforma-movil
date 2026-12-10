using UnityEngine;
using UnityEngine.InputSystem;

namespace Platform.Infrastructure
{
    /// <summary>
    /// Fontanero's own movement (A/D along the course, jump, gravity), all in FixedUpdate through the controller.
    /// The demo is seen from the side: the character lives in one plane (X fixed) and walks along Z.
    /// What the platform adds (displacement and turn) arrives as arguments: this class does not know the modes.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMover : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float jumpSpeed = 7f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float turnSpeed = 720f;

        private CharacterController _body;
        private float _verticalSpeed;
        private Vector3 _airCarry;
        private bool _jumpQueued;
        private Vector3 _startPosition;
        private Quaternion _startRotation;
        private float _planeX;
        private float _facing;
        private float _tilt;

        public Vector3 Position { get { return transform.position; } }

        /// <summary>Movement given by code (-1..1 along the course) instead of the keyboard. Null = keyboard.</summary>
        public float? ScriptedMove { get; set; }

        /// <summary>Ask for a jump from code, like pressing Space.</summary>
        public void QueueJump() { _jumpQueued = true; }

        /// <summary>The velocity the character gives itself (WASD), without what the platform adds.</summary>
        public Vector3 OwnVelocity { get; private set; }

        private void Awake()
        {
            _body = GetComponent<CharacterController>();
            _startPosition = transform.position;
            _startRotation = transform.rotation;
            _planeX = transform.position.x;
            _facing = transform.eulerAngles.y;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame) _jumpQueued = true;
        }

        /// <summary>True if a jump was asked for and the character is on the ground. Clears the request.</summary>
        public bool ConsumeJump()
        {
            bool jump = _jumpQueued && _body.isGrounded;
            _jumpQueued = false;
            return jump;
        }

        /// <summary>Start a jump. The platform's velocity is kept in the air (or it is zero if it was lost).</summary>
        public void Jump(Vector3 platformVelocity)
        {
            _verticalSpeed = jumpSpeed + platformVelocity.y;
            _airCarry = new Vector3(0f, 0f, platformVelocity.z);
        }

        /// <param name="carriedMove">What the platform moves the character this step.</param>
        /// <param name="turnDelta">What the platform turns the character this step, in degrees (it leans with it).</param>
        /// <param name="holdTilt">True while the character is stuck to a platform that turns it; if not, it straightens up.</param>
        public void Step(float deltaTime, Vector3 carriedMove, float turnDelta, bool holdTilt)
        {
            Vector3 direction = ReadDirection();
            OwnVelocity = direction * moveSpeed;

            // Facing (Y) and lean (X) are kept apart, so walking does not undo what the platform did.
            if (turnDelta != 0f || holdTilt) _tilt += turnDelta;
            else _tilt = Mathf.MoveTowards(_tilt, 0f, turnSpeed * 0.25f * deltaTime);
            if (direction.sqrMagnitude > 0f)
                _facing = Mathf.MoveTowardsAngle(_facing, Quaternion.LookRotation(direction).eulerAngles.y, turnSpeed * deltaTime);
            transform.rotation = Quaternion.Euler(_tilt, 0f, 0f) * Quaternion.Euler(0f, _facing, 0f);

            if (_body.isGrounded && _verticalSpeed <= 0f)
            {
                _verticalSpeed = -2f;
                _airCarry = Vector3.zero;
            }
            else
            {
                _verticalSpeed += gravity * deltaTime;
            }

            // What the platform gives is added to the position as it is (exact, like the use case says), not through
            // Move: the platform has already moved and overlaps the feet, and Move would push the character out on top
            // of the displacement. The character's own movement (gravity, contact) is resolved afterwards.
            if (carriedMove.sqrMagnitude > 0f)
            {
                _body.enabled = false;
                transform.position += new Vector3(0f, carriedMove.y, carriedMove.z);
                _body.enabled = true;
            }
            Vector3 own = direction * moveSpeed + _airCarry + Vector3.up * _verticalSpeed;
            _body.Move(own * deltaTime);

            // Never leave the plane the camera sees.
            Vector3 position = transform.position;
            if (!Mathf.Approximately(position.x, _planeX))
            {
                position.x = _planeX;
                _body.enabled = false;
                transform.position = position;
                _body.enabled = true;
            }
        }

        /// <summary>Back to where the scene started.</summary>
        public void ResetToStart() { PlaceAt(_startPosition); }

        /// <summary>Put the character somewhere (facing the way it started) and stop its movement.</summary>
        public void PlaceAt(Vector3 position)
        {
            _body.enabled = false;
            position.x = _planeX;
            transform.SetPositionAndRotation(position, _startRotation);
            _body.enabled = true;
            _tilt = 0f;
            _facing = _startRotation.eulerAngles.y;
            var smoothing = GetComponent<VisualInterpolator>();
            if (smoothing != null) smoothing.SnapToCurrent();
            _verticalSpeed = 0f;
            _airCarry = Vector3.zero;
            _jumpQueued = false;
        }

        private Vector3 ReadDirection()
        {
            if (ScriptedMove.HasValue) return new Vector3(0f, 0f, ScriptedMove.Value);
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return Vector3.zero;
            // Seen from the side camera, the course runs to the right (+Z).
            float z = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
            return new Vector3(0f, 0f, z);
        }
    }
}
