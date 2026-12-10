using UnityEngine;

namespace Platform.Presentation
{
    /// <summary>
    /// Layer 6: the character's velocity split in its own part (cyan, on the left) and the part the platform gives
    /// (magenta, below). They start one above the other, not one after the other, so they never lie on top of each
    /// other even on a straight line. The sum (white, above the head) is off until the key for it is pressed.
    /// </summary>
    public class CarriedView : MonoBehaviour
    {
        [SerializeField] private Color ownColor = new Color(0f, 0.9f, 1f);
        [SerializeField] private Color carriedColor = new Color(1f, 0.1f, 0.8f);
        [SerializeField] private Color totalColor = new Color(1f, 1f, 1f);
        [SerializeField] private float shaftRadius = 0.065f;
        [SerializeField] private float headRadius = 0.22f;
        [SerializeField] private float headLength = 0.55f;
        [SerializeField] private float lengthPerSpeed = 0.6f;
        [Tooltip("How far to each side of the character the two arrows start (metres).")]
        [SerializeField] private float sideOffset = 0.7f;
        [Tooltip("How high above the centre of the character the sum is drawn (metres).")]
        [SerializeField] private float totalHeight = 1.25f;

        private Arrow3D _own;
        private Arrow3D _carried;
        private Arrow3D _total;

        /// <summary>Whether the sum arrow is drawn.</summary>
        public bool ShowTotal { get; private set; }

        public void ToggleTotal() { ShowTotal = !ShowTotal; }

        /// <param name="origin">The centre of the character.</param>
        public void Show(Vector3 origin, Vector3 own, Vector3 carried)
        {
            if (_own == null) Build();

            // The two arrows go one above the other, across the direction of travel (seen from the side camera).
            Vector3 total = own + carried;
            Vector3 along = total.sqrMagnitude > 0.0001f ? total.normalized : Vector3.forward;
            Vector3 side = Vector3.Cross(Vector3.right, along);
            if (side.y > 0f) side = -side; // the character's own arrow always goes on top

            Vector3 ownArrow = own * lengthPerSpeed;
            Vector3 carriedArrow = carried * lengthPerSpeed;
            _own.Set(origin - side * sideOffset, ownArrow);
            _carried.Set(origin + side * sideOffset, carriedArrow);

            if (ShowTotal) _total.Set(origin + Vector3.up * totalHeight, ownArrow + carriedArrow);
            else _total.Hide();
        }

        private void Build()
        {
            _own = new Arrow3D(transform, ownColor, shaftRadius, headRadius, headLength);
            _carried = new Arrow3D(transform, carriedColor, shaftRadius, headRadius, headLength);
            _total = new Arrow3D(transform, totalColor, shaftRadius, headRadius, headLength);
        }
    }
}
