using System;

namespace Platform.Infrastructure
{
    /// <summary>Announces that the scene starts again (R, or falling into the void), so trails and the like are forgotten.</summary>
    public static class SceneRestart
    {
        public static event Action Raised;

        public static void Raise()
        {
            if (Raised != null) Raised();
        }
    }
}
