using UnityEngine;

public class POIPulse : MonoBehaviour
{
    [SerializeField] string poiID = "stari";
    [SerializeField] float lowPulse = 0f;
    [SerializeField] float highPulse = 4f;
    [SerializeField] float seconds = 3f;

    Light spotlightObject;
    float normalIntensity;
    float normalRange;
    float normalScale;
    bool pressed;

    string Key => "POI_" + poiID + "_pressed";
    
    void Awake()
    {
        spotlightObject = GetComponent<Light>();
        normalIntensity = spotlightObject.intensity;
        pressed = PlayerPrefs.GetInt(Key, 0) == 1; // PlayerPrefs ne spašava boolove iz nekog razloga.
        normalRange = spotlightObject.range;
        normalScale = transform.lossyScale.x;   
    }

    void Update()
    {
        float pulse = 1f;
        if (!pressed)
        {
            float periodicPulse = Mathf.Sin(Time.time * 2f * Mathf.PI / seconds);
            float t = (periodicPulse + 1f) / 2f;
            pulse = Mathf.Lerp(lowPulse, highPulse, t);
        }

        float zoom = transform.lossyScale.x / normalScale;
        spotlightObject.range = normalRange * zoom;
        spotlightObject.intensity = normalIntensity * pulse * zoom * zoom;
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
