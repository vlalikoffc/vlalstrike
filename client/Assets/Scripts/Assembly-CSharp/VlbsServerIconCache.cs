using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Vlbs.Protocol;

public static class VlbsServerIconCache
{
    private const int MaxTextureSize = 256;
    private const string IconFolder = "server_icons";

    private static readonly Dictionary<string, Texture2D> Textures = new Dictionary<string, Texture2D>();

    public static Texture2D GetTexture(VlbsServerEntry entry)
    {
        if (entry == null)
        {
            return null;
        }
        Texture2D cached;
        if (Textures.TryGetValue(entry.Key, out cached))
        {
            return cached != null ? cached : null;
        }
        string path = FilePath(entry);
        if (!File.Exists(path))
        {
            return null;
        }
        byte[] bytes;
        try
        {
            bytes = File.ReadAllBytes(path);
        }
        catch (Exception exception)
        {
            Debug.LogWarning("[VLBS] Failed to read icon cache: " + exception.Message);
            return null;
        }
        Texture2D texture = Decode(bytes);
        if (texture == null)
        {
            return null;
        }
        Textures[entry.Key] = texture;
        return texture;
    }

    public static Texture2D Store(VlbsServerEntry entry, byte[] bytes)
    {
        if (entry == null || !IsValidJpeg(bytes))
        {
            return null;
        }
        Texture2D texture = Decode(bytes);
        if (texture == null)
        {
            return null;
        }
        string path = FilePath(entry);
        string tempPath = path + ".tmp";
        try
        {
            string folder = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }
            File.WriteAllBytes(tempPath, bytes);
            if (File.Exists(path))
            {
                File.Replace(tempPath, path, null);
            }
            else
            {
                File.Move(tempPath, path);
            }
        }
        catch (Exception exception)
        {
            Debug.LogWarning("[VLBS] Failed to save icon cache: " + exception.Message);
            TryDelete(tempPath);
            UnityEngine.Object.Destroy(texture);
            return null;
        }
        Texture2D previous;
        if (Textures.TryGetValue(entry.Key, out previous) && previous != null && previous != texture)
        {
            UnityEngine.Object.Destroy(previous);
        }
        Textures[entry.Key] = texture;
        return texture;
    }

    private static Texture2D Decode(byte[] bytes)
    {
        if (!IsValidJpeg(bytes))
        {
            return null;
        }
        Texture2D source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!source.LoadImage(bytes) || source.width <= 0 || source.height <= 0)
        {
            UnityEngine.Object.Destroy(source);
            return null;
        }
        return ResizeIfNeeded(source);
    }

    private static Texture2D ResizeIfNeeded(Texture2D source)
    {
        int width = source.width;
        int height = source.height;
        if (width <= MaxTextureSize && height <= MaxTextureSize)
        {
            source.filterMode = FilterMode.Bilinear;
            source.wrapMode = TextureWrapMode.Clamp;
            return source;
        }
        float scale = (float)MaxTextureSize / Mathf.Max(width, height);
        int targetWidth = Mathf.Max(1, Mathf.RoundToInt(width * scale));
        int targetHeight = Mathf.Max(1, Mathf.RoundToInt(height * scale));
        RenderTexture target = RenderTexture.GetTemporary(targetWidth, targetHeight, 0, RenderTextureFormat.ARGB32);
        RenderTexture previous = RenderTexture.active;
        try
        {
            Graphics.Blit(source, target);
            RenderTexture.active = target;
            Texture2D resized = new Texture2D(targetWidth, targetHeight, TextureFormat.RGBA32, false);
            resized.ReadPixels(new Rect(0f, 0f, targetWidth, targetHeight), 0, 0);
            resized.Apply();
            resized.filterMode = FilterMode.Bilinear;
            resized.wrapMode = TextureWrapMode.Clamp;
            return resized;
        }
        finally
        {
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            UnityEngine.Object.Destroy(source);
        }
    }

    private static bool IsValidJpeg(byte[] bytes)
    {
        if (bytes == null || bytes.Length < 3 || bytes.Length > VlbsConstants.MaxIconBytes)
        {
            return false;
        }
        return bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF;
    }

    private static string FilePath(VlbsServerEntry entry)
    {
        string folder = Path.Combine(Application.persistentDataPath, IconFolder);
        return Path.Combine(folder, entry.Host + "_" + entry.Port + ".jpg");
    }

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch (Exception)
        {
        }
    }
}
