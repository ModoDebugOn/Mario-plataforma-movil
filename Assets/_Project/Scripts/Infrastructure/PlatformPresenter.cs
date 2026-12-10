using Platform.Application;
using Platform.Presentation;

namespace Platform.Infrastructure
{
    /// <summary>Implements the session's output: turns its state into simple values and pushes them to the view.</summary>
    public class PlatformPresenter : IPlatformOutput
    {
        private readonly HudView _view;

        public PlatformPresenter(HudView view) { _view = view; }

        /// <summary>The last state shown, for the debug layers.</summary>
        public CarryState Last { get; private set; }

        public void Show(CarryState state)
        {
            Last = state;
            if (_view == null) return;
            _view.Show(ModeName(state.Mode), state.OnPlatform, state.PlatformVelocity.Length(),
                state.CarriedVelocity.Length(), state.TurnSpeed, state.DistanceToCenter, state.KeepVelocityOnJump);
        }

        private static string ModeName(CarryMode mode)
        {
            switch (mode)
            {
                case CarryMode.None: return "F1 · Nada";
                case CarryMode.Friction: return "F2 · Rozamiento";
                case CarryMode.Parented: return "F3 · Colgado de la plataforma";
                default: return "F4 · Desplazamiento heredado";
            }
        }
    }
}
