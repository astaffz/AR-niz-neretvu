using UnityEngine;

public class POIInfo : MonoBehaviour
{
    public string title;
    [TextArea(4, 12)] public string text;
    public Sprite picture;
    public AudioSource[] sounds;
    public float scrollWidth = 668f;
    public float scrollHeight = 904f;
}
