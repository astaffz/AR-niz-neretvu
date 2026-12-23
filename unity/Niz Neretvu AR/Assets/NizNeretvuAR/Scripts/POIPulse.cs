using UnityEngine;

public class POIPulse : MonoBehaviour
{
    [SerializeField] string poiID = "stari";
    [SerializeField] float lowPulse = 0f;
    [SerializeField] float highPulse = 4f;
    [SerializeField] float seconds = 3f;

    Light spotlightObject;
    float normalIntensity;
    bool pressed;

    string Key => "POI_" + poiID + "_pressed";
    
    void Awake()
    {
        spotlightObject = GetComponent<Light>();
        normalIntensity = spotlightObject.intensity;
        pressed = PlayerPrefs.GetInt(Key, 0) == 1; // PlayerPrefs ne spašava boolove iz nekog razloga.
    }

    void Update()
    {
        if (pressed) return;

        float periodicPulse = Mathf.Sin(Time.time * 2f * Mathf.PI / seconds);
        float t = (periodicPulse + 1f) / 2f; // Normalizacija sinusa sa [-1,1] na [0,1] zbog linearne interpolacije.
        spotlightObject.intensity = normalIntensity * Mathf.Lerp(lowPulse, highPulse, t); // intepoliraj na [lowPulse, highPulse]

        
    }

    [ContextMenu("Press POI")]
    public void MarkPressed()
    {
        pressed = true;
        spotlightObject.intensity = normalIntensity;
        PlayerPrefs.SetInt(Key, 1);
        PlayerPrefs.Save();
    }

    [ContextMenu("Reset POI press")]
    public void ResetPressed()
    {
        pressed = false;
        PlayerPrefs.DeleteKey(Key);
    }
}
