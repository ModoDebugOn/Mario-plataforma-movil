namespace Platform.Domain
{
    /// <summary>Decides if the feet are on top of a platform surface (what the downward ray finds).</summary>
    public static class FootProbe
    {
        /// <summary>Small margin so a foot that sinks a little into the surface still counts.</summary>
        private const float Sink = 0.01f;

        /// <param name="feetY">Height of the feet.</param>
        /// <param name="surfaceY">Height of the platform surface right below.</param>
        public static bool IsOnTop(float feetY, float surfaceY, float rayLength)
        {
            float gap = feetY - surfaceY;
            return gap >= -Sink && gap <= rayLength;
        }
    }
}
