using UnityEngine;
using UnityEngine.UI;

// Low-resolution, low-contrast TV noise; independent of the game's random state.
[RequireComponent(typeof(RawImage))]
public class ChapterStatic : MonoBehaviour
{
    private Texture2D noise;
    private readonly Color32[] pixels = new Color32[48 * 64];
    private readonly System.Random random = new System.Random();
    private float nextFrame;

    private void Awake()
    {
        Initialize();
    }

    public void Initialize()
    {
        if (noise != null) return;
        noise = new Texture2D(48, 64, TextureFormat.RGBA32, false);
        noise.filterMode = FilterMode.Point;
        noise.wrapMode = TextureWrapMode.Clamp;
        var image = GetComponent<RawImage>();
        image.texture = noise;
        image.raycastTarget = false;
        RefreshNoise();
    }

    private void Update()
    {
        if (Time.unscaledTime < nextFrame) return;
        nextFrame = Time.unscaledTime + .125f;
        RefreshNoise();
    }

    private void RefreshNoise()
    {
        for (int i = 0; i < pixels.Length; i++)
        {
            byte shade = (byte)random.Next(55, 94);
            pixels[i] = new Color32(shade, (byte)(shade - 8), (byte)(shade + 12), 255);
        }
        noise.SetPixels32(pixels);
        noise.Apply(false);
    }

    private void OnDestroy()
    {
        if (noise == null) return;
        if (Application.isPlaying) Destroy(noise);
        else DestroyImmediate(noise);
    }
}
