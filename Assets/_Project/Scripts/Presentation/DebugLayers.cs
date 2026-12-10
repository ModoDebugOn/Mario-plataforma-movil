using System.Linq;
using UnityEngine;

namespace Platform.Presentation
{
    /// <summary>Turns the debug layers on and off. They start off.</summary>
    public class DebugLayers : MonoBehaviour
    {
        [SerializeField] private GameObject[] layers;

        private bool[] _on;

        /// <summary>Optional: without it the layers change at once.</summary>
        public IDebugSwitch Switch { get; set; }

        private void Awake()
        {
            _on = new bool[layers.Length];
            Apply(_on);
        }

        public void Toggle(int index)
        {
            var wanted = (bool[])_on.Clone();
            wanted[index] = !wanted[index];
            Change(wanted);
        }

        /// <summary>Changes one layer at once, without the switch.</summary>
        public void Set(int index, bool on)
        {
            _on[index] = on;
            Apply(_on);
        }

        public void ToggleAll()
        {
            bool turnOn = !_on.All(on => on);
            Change(Enumerable.Repeat(turnOn, _on.Length).ToArray());
        }

        private void Change(bool[] wanted)
        {
            if (Switch != null && Switch.IsBusy) return;

            bool before = _on.Any(on => on);
            bool after = wanted.Any(on => on);
            _on = wanted;

            // The switch only shows up when debug mode as a whole turns on or off.
            if (Switch == null || before == after) Apply(wanted);
            else if (after) Switch.TurnOn(() => Apply(wanted));
            else Switch.TurnOff(() => Apply(wanted));
        }

        private void Apply(bool[] state)
        {
            for (int i = 0; i < layers.Length; i++) layers[i].SetActive(state[i]);
        }
    }
}
