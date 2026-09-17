using UnityEngine;

[System.Serializable]
public class LevelIntro
{
    public string title;
    [TextArea(3, 6)] public string body;
    public Sprite image;
}