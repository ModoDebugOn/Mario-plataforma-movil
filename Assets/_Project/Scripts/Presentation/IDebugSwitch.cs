using System;

namespace Platform.Presentation
{
    /// <summary>An animation that announces the debug layers. It applies the change when it is ready.</summary>
    public interface IDebugSwitch
    {
        bool IsBusy { get; }

        void TurnOn(Action apply);

        void TurnOff(Action apply);
    }
}
