using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class POISound : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private Sprite playIcon;
    [SerializeField] private Sprite pauseIcon;
    [SerializeField] private Image waveFull;
    [SerializeField] private TMP_Text time;

    private AudioSource[] sources;    // on the map, the first one drives the time and the wave

    public void Use(AudioSource[] newSources)
    {
        sources = newSources;
        gameObject.SetActive(sources.Length > 0);
    }

    private void OnEnable()
    {
        if (sources == null) return;

        foreach (AudioSource source in sources)
        {
            source.Stop();
            source.Play();    // from the start
        }
    }

    private void OnDisable()
    {
        if (sources == null) return;

        foreach (AudioSource source in sources)
            if (source != null) source.UnPause();    // the background never stays paused
    }

    public void Toggle()
    {
        bool pause = sources[0].isPlaying;

        foreach (AudioSource source in sources)
        {
            if (pause) source.Pause();
            else source.UnPause();
        }
    }

    private void Update()
    {
        if (sources == null || sources[0] == null) return;

        AudioSource main = sources[0];
        icon.sprite = main.isPlaying ? pauseIcon : playIcon;
        waveFull.fillAmount = main.time / main.clip.length;

        int now = (int)main.time;
        int end = (int)main.clip.length;
        time.SetText("{0}:{1:00} / {2}:{3:00}", now / 60, now % 60, end / 60, end % 60);
    }
}
