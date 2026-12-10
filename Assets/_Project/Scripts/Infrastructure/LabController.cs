using Platform.Presentation;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Platform.Infrastructure
{
    /// <summary>Controls of the Lab scene: kind of platform (T), speed, repeat, slow motion and hiding the text.</summary>
    public class LabController : MonoBehaviour
    {
        private const float SlowMotion = 0.25f;
        private const float Thickness = 0.4f;

        private struct Kind
        {
            public string Name;
            public Vector3 Center;
            public Vector3 Axis;
            public float Travel;
            public bool Turns;
            public Vector3 Size;
            public Vector3 PlayerOffset; // where Fontanero starts, relative to the platform centre (on top)
        }

        // Seen from the side: the course runs along Z (to the right on screen). The platforms are thin slabs in X.
        private static readonly Kind[] Kinds =
        {
            new Kind { Name = "lineal", Center = new Vector3(0, 0.4f, 0), Axis = Vector3.forward, Travel = 8f,
                       Size = new Vector3(2, Thickness, 5), PlayerOffset = Vector3.zero },
            new Kind { Name = "vertical (ascensor)", Center = new Vector3(0, 2.4f, 0), Axis = Vector3.up, Travel = 4f,
                       Size = new Vector3(2, Thickness, 5), PlayerOffset = Vector3.zero },
            new Kind { Name = "basculante", Center = new Vector3(0, 0.4f, 0), Axis = Vector3.forward, Travel = 0f, Turns = true,
                       Size = new Vector3(2, Thickness, 12), PlayerOffset = new Vector3(0, 0, 2.5f) },
            new Kind { Name = "lineal y basculante", Center = new Vector3(0, 0.4f, 0), Axis = Vector3.forward, Travel = 6f, Turns = true,
                       Size = new Vector3(2, Thickness, 12), PlayerOffset = new Vector3(0, 0, 2.5f) },
        };

        [SerializeField] private MovingPlatform platform;
        [SerializeField] private PlayerMover player;
        [SerializeField] private HudView hud;

        [Tooltip("A point stuck to the platform, put under the character's feet at the start (for the trail layer).")]
        [SerializeField] private Transform anchor;

        private int _kind;

        private void Start() { Apply(0); }

        /// <summary>Choose the kind of platform by code (0 lineal, 1 ascensor, 2 basculante), like pressing T.</summary>
        public void Select(int kind) { Apply(kind); }

        private void Apply(int index)
        {
            _kind = index;
            Kind kind = Kinds[index];
            platform.transform.localScale = kind.Size;
            platform.Configure(kind.Center, kind.Axis, kind.Travel, 0f);
            UpdateTurn();
            hud.SetPlatformType(kind.Name);
            PlacePlayer();
        }

        /// <summary>On a turning platform the speed number is the speed of its end, so the turn is speed / half its length.</summary>
        private void UpdateTurn()
        {
            Kind kind = Kinds[_kind];
            float radius = kind.Size.z * 0.5f;
            platform.TurnDegreesPerSecond = kind.Turns ? platform.Speed / radius * Mathf.Rad2Deg : 0f;
        }

        private void PlacePlayer()
        {
            Kind kind = Kinds[_kind];
            // Platform top + half the capsule (1 m) + a small gap.
            Vector3 position = kind.Center + kind.PlayerOffset + Vector3.up * (Thickness * 0.5f + 1.03f);
            player.PlaceAt(position);

            if (anchor != null)
            {
                anchor.SetParent(platform.transform, false);
                anchor.position = position - Vector3.up * 1f; // the feet
            }
            SceneRestart.Raise();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            // Spanish layout: "-" and "+" are on other physical keys, so several are accepted.
            if (keyboard.minusKey.wasPressedThisFrame || keyboard.numpadMinusKey.wasPressedThisFrame || keyboard.slashKey.wasPressedThisFrame)
            {
                platform.Speed -= 1f;
                UpdateTurn();
            }
            if (keyboard.equalsKey.wasPressedThisFrame || keyboard.numpadPlusKey.wasPressedThisFrame || keyboard.rightBracketKey.wasPressedThisFrame)
            {
                platform.Speed += 1f;
                UpdateTurn();
            }

            if (keyboard.tKey.wasPressedThisFrame) Apply((_kind + 1) % Kinds.Length);
            if (keyboard.rKey.wasPressedThisFrame)
            {
                platform.ResetToStart();
                PlacePlayer();
            }
            if (keyboard.mKey.wasPressedThisFrame)
                Time.timeScale = Mathf.Approximately(Time.timeScale, 1f) ? SlowMotion : 1f;
            if (keyboard.hKey.wasPressedThisFrame) hud.ToggleVisible();
        }

        private void OnDisable() { Time.timeScale = 1f; }
    }
}
