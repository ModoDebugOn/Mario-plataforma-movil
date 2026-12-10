using UnityEngine;

namespace Platform.Presentation
{
    /// <summary>Paints a one-metre grid on the floor, so it is obvious who moves and who does not.</summary>
    [RequireComponent(typeof(Renderer))]
    public class FloorGridView : MonoBehaviour
    {
        [SerializeField] private float metres = 40f;
        [SerializeField] private Color ground = new Color(0.16f, 0.18f, 0.22f);
        [SerializeField] private Color line = new Color(0.45f, 0.75f, 0.95f);

        private void Awake()
        {
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, true)
            {
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 8
            };
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    texture.SetPixel(x, y, x < 2 || y < 2 ? line : ground);
            texture.Apply();

            Material material = GetComponent<Renderer>().material;
            material.SetTexture("_BaseMap", texture);
            material.SetColor("_BaseColor", Color.white);
            material.SetTextureScale("_BaseMap", new Vector2(metres, metres));
        }
    }
}
