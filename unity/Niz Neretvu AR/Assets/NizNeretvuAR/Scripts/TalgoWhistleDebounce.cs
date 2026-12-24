using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class TalgoWhistleDebounce : MonoBehaviour
{
    [SerializeField] private float tootSeconds = 14.3f;   

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
    }

    public void Toot()
    {
        // still tooting: ignore the tap
        if (source.isPlaying && source.time < tootSeconds) return;

        source.Play();
    }
}