using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AmbienceSoundManager : MonoBehaviour
{

    [SerializeField] private POIFocus focusManager;
    [SerializeField] private Transform viewInFocus;
    [SerializeField] private float loudness = 0.3f;
    [SerializeField] private float fadeSeconds = 1f;

    private AudioSource ambienceSource;

    private void Awake()
    {
        ambienceSource = GetComponent<AudioSource>();
        ambienceSource.loop = true;
        ambienceSource.volume = 0f;
        ambienceSource.Play();
    }

    private void Update()
    {
        // Uvijek pušta al tek kada se približava il udavalja se pali zvuk.
        float goal = focusManager.CurrentView == viewInFocus ? loudness : 0f;
        ambienceSource.volume = Mathf.MoveTowards(ambienceSource.volume, goal, loudness * Time.deltaTime / fadeSeconds);
    }
}

