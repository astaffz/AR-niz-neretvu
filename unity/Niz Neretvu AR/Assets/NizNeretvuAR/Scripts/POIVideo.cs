using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

[RequireComponent(typeof(VideoPlayer))]
public class POIVideo : MonoBehaviour
{
    [SerializeField] private VideoPlayer player;
    [SerializeField] private RawImage screen;
    [SerializeField] private Texture cover;            // the still shown before the first tap
    [SerializeField] private GameObject playButton;    // visible while the video isn't playing

    public static bool IsPlaying { get; private set; }    // ViewSounds silences the map meanwhile

    public void Use(VideoClip clip)
    {
        if (clip != null) player.clip = clip;
        gameObject.SetActive(clip != null);
    }

    private void OnDisable()
    {
        player.Stop();    // the next visit starts from the cover again
        IsPlaying = false;
    }

    public void Toggle()
    {
        if (player.isPlaying) player.Pause();
        else player.Play();
    }

    private void Update()
    {
        IsPlaying = player.isPlaying;
        playButton.SetActive(!IsPlaying);

        bool started = (player.isPlaying || player.isPaused) && player.frame >= 0;
        screen.texture = started ? player.texture : cover;
    }
}
