using UnityEngine;

public static class VlbsServerRowIcons
{
    private const int IconSize = 32;

    private static Texture2D _edit;
    private static Texture2D _delete;

    public static Texture2D Edit
    {
        get
        {
            if (_edit == null)
            {
                _edit = BuildPencil();
            }
            return _edit;
        }
    }

    public static Texture2D Delete
    {
        get
        {
            if (_delete == null)
            {
                _delete = BuildCross();
            }
            return _delete;
        }
    }

    private static Texture2D BuildPencil()
    {
        float[] pixels = new float[IconSize * IconSize];
        Vector2 start = new Vector2(5f, 5f);
        Vector2 end = new Vector2(25f, 25f);
        for (int y = 0; y < IconSize; y++)
        {
            for (int x = 0; x < IconSize; x++)
            {
                float t;
                float distance = DistanceToSegment(new Vector2(x, y), start, end, out t);
                float halfWidth = Mathf.Lerp(0.8f, 2.4f, Mathf.Clamp01(t / 0.25f));
                float alpha = Mathf.Clamp01(halfWidth + 0.5f - distance);
                if (t > 0.78f && t < 0.86f)
                {
                    alpha = 0f;
                }
                pixels[y * IconSize + x] = alpha;
            }
        }
        return CreateTexture(pixels);
    }

    private static Texture2D BuildCross()
    {
        float[] pixels = new float[IconSize * IconSize];
        Vector2 start = new Vector2(8f, 8f);
        Vector2 end = new Vector2(24f, 24f);
        Vector2 otherStart = new Vector2(8f, 24f);
        Vector2 otherEnd = new Vector2(24f, 8f);
        for (int y = 0; y < IconSize; y++)
        {
            for (int x = 0; x < IconSize; x++)
            {
                Vector2 point = new Vector2(x, y);
                float ignored;
                float one = DistanceToSegment(point, start, end, out ignored);
                float two = DistanceToSegment(point, otherStart, otherEnd, out ignored);
                pixels[y * IconSize + x] = Mathf.Clamp01(3.1f - Mathf.Min(one, two));
            }
        }
        return CreateTexture(pixels);
    }

    private static float DistanceToSegment(Vector2 point, Vector2 start, Vector2 end, out float t)
    {
        Vector2 segment = end - start;
        float lengthSquared = segment.sqrMagnitude;
        t = lengthSquared > 0.0001f ? Mathf.Clamp01(Vector2.Dot(point - start, segment) / lengthSquared) : 0f;
        return Vector2.Distance(point, start + segment * t);
    }

    private static Texture2D CreateTexture(float[] whiteAlpha)
    {
        Texture2D texture = new Texture2D(IconSize, IconSize, TextureFormat.RGBA32, false);
        texture.hideFlags = HideFlags.HideAndDontSave;
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;
        Color[] colors = new Color[whiteAlpha.Length];
        for (int i = 0; i < whiteAlpha.Length; i++)
        {
            colors[i] = new Color(1f, 1f, 1f, Mathf.Clamp01(whiteAlpha[i]));
        }
        texture.SetPixels(colors);
        texture.Apply();
        return texture;
    }
}
