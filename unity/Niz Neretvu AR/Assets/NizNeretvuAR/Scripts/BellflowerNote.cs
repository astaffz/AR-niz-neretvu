using UnityEngine;
using UnityEngine.EventSystems;


[RequireComponent(typeof(AudioSource))]
public class BellflowerNote : MonoBehaviour, IPointerClickHandler
{

    [SerializeField] private Renderer bellflower;
    [SerializeField] private Material glowingMaterial;

    [SerializeField] private float semitones;
    [SerializeField] private POIFocus focus;
    [SerializeField] private Transform POIView;

    [Header("Swinging Animation")]
    [SerializeField] private float angle = 20f;
    [SerializeField] private float time = 0.7f;

    private AudioSource noteSource;
    private Material normalMaterial;
    private Quaternion resting;
    private float swing;


    private void Awake()
    {
        noteSource = GetComponent<AudioSource>();
        noteSource.pitch = Mathf.Pow(2f, semitones / 12f);
        normalMaterial = bellflower.sharedMaterial;
        resting = bellflower.transform.localRotation;
    }

    public void Play()
    {
        noteSource.Play(); swing = 1f;
    }

    private void Update()
    {
        bellflower.sharedMaterial = noteSource.isPlaying ? glowingMaterial : normalMaterial;
        swing = Mathf.MoveTowards(swing, 0f, Time.deltaTime / time);
        float currentAngle = Mathf.Sin((1f - swing) * 4f * Mathf.PI) * swing * angle;
        bellflower.transform.localRotation = Quaternion.AngleAxis(currentAngle, Vector3.forward) * resting;

    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (focus.CurrentView == POIView)
            Play();
        else
            focus.Focus(POIView);
    }

}
