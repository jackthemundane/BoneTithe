using System.IO;
using UnityEditor;
using UnityEngine;

public class IconCapture
{
    private const int Size = 512;
    private const string FileName = "Icon_Lantern_UnLit.png";

    [MenuItem("Tools/Capture Icon")]
    private static void Capture()
    {
        Camera camera = Camera.main;

        RenderTexture target = new RenderTexture(Size, Size, 24, RenderTextureFormat.ARGB32);
        camera.targetTexture = target;
        camera.Render();

        RenderTexture.active = target;

        Texture2D image = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
        image.ReadPixels(new Rect(0, 0, Size, Size), 0, 0);
        image.Apply();

        camera.targetTexture = null;
        RenderTexture.active = null;
        Object.DestroyImmediate(target);

        string folder = Path.Combine(Application.dataPath, "_Project/Art/Icons");
        Directory.CreateDirectory(folder);

        string path = Path.Combine(folder, FileName);
        File.WriteAllBytes(path, image.EncodeToPNG());

        Object.DestroyImmediate(image);

        AssetDatabase.Refresh();
        Debug.Log($"Saved {path}");
    }
}