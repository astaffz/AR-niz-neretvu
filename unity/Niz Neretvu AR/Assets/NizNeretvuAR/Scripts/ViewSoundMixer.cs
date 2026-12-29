using UnityEngine;
using UnityEngine.Audio;

public class ViewSounds : MonoBehaviour
{
    [SerializeField] private POIFocus focus;           // Mapa
    [SerializeField] private AudioMixer mixer;         // MapMixer
    [SerializeField] private Transform[] muteViews;    // silent in these
    [SerializeField] private Transform[] dimViews;     // quieter in these
    [SerializeField] private float dimLevel = 0.3f;
    [SerializeField] private float fadeSeconds = 1f;

    private float level = 1f;

    private bool IsOpen(Transform[] views)
    {
        foreach (Transform view in views)
            if (view != null && view == focus.CurrentView)
                return true;

        return false;
    }

    private void Update()
    {
        float goal = 1f;
        if (IsOpen(dimViews)) goal = dimLevel;
        if (IsOpen(muteViews) || POIVideo.IsPlaying) goal = 0f;

        level = Mathf.MoveTowards(level, goal, Time.deltaTime / fadeSeconds);
        mixer.SetFloat("MapVolume", Mathf.Log10(Mathf.Max(level, 0.0001f)) * 20f);
    }
}
