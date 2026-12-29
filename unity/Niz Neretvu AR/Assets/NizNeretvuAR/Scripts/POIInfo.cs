using UnityEngine;
using UnityEngine.Video;

public class POIInfo : MonoBehaviour
{
    public string title;
    [TextArea(4, 12)] public string text;
    public Sprite picture;
    public AudioSource[] sounds;
    public VideoClip video;
    public bool showSeasons;
    public BellflowerSong song;
    public bool opensFishingGame;
    public float scrollWidth = 668f;
    public float scrollHeight = 904f;
}
