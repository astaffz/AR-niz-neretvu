using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

[RequireComponent(typeof(SplineContainer))]
public class TalgoOnTrack : MonoBehaviour
{
    [SerializeField] private Transform train;        // sm_talgo_zfbih
    [SerializeField] private Transform lightHolder;  // Talgo_Light
    [SerializeField] private float seconds = 106f;   // time for the whole railway
    [SerializeField] private float pause = 4f;       // empty track before the next run

    [Header("Station stop")]
    [SerializeField] private POIFocus focus;         // Mapa
    [SerializeField] private Transform view;         // POIView_Talgo
    [SerializeField] private Transform front;        // Talgo_Front, turns with the locomotive
    [SerializeField] private AudioSource chug;       // Talgo_Light
    [SerializeField] private AudioSource whistle;    // Talgo_Whistle
    [SerializeField] private AudioSource steam;      // Talgo_Steam
    [SerializeField] private float brakeSeconds = 2f;


    private static readonly float3[] points =
    {
        new float3( 0.1620f, 0.0160f,  0.3193f), new float3( 0.1438f, 0.0159f,  0.3324f),
        new float3( 0.1235f, 0.0159f,  0.3437f), new float3( 0.1035f, 0.0159f,  0.3531f),
        new float3( 0.0818f, 0.0167f,  0.3541f), new float3( 0.0577f, 0.0188f,  0.3608f),
        new float3( 0.0326f, 0.0172f,  0.3599f), new float3( 0.0088f, 0.0156f,  0.3609f),
        new float3(-0.0112f, 0.0158f,  0.3541f), new float3(-0.0265f, 0.0158f,  0.3301f),
        new float3(-0.0421f, 0.0153f,  0.3199f), new float3(-0.0582f, 0.0161f,  0.3080f),
        new float3(-0.0660f, 0.0143f,  0.2857f), new float3(-0.0769f, 0.0142f,  0.2625f),
        new float3(-0.0889f, 0.0140f,  0.2442f), new float3(-0.0937f, 0.0139f,  0.2230f),
        new float3(-0.1128f, 0.0136f,  0.2049f), new float3(-0.1186f, 0.0134f,  0.1859f),
        new float3(-0.1176f, 0.0134f,  0.1583f), new float3(-0.1156f, 0.0131f,  0.1371f),
        new float3(-0.1027f, 0.0129f,  0.1139f), new float3(-0.0949f, 0.0128f,  0.0907f),
        new float3(-0.0868f, 0.0126f,  0.0691f), new float3(-0.0616f, 0.0124f,  0.0539f),
        new float3(-0.0496f, 0.0125f,  0.0428f), new float3(-0.0318f, 0.0126f,  0.0235f),
        new float3(-0.0134f, 0.0130f,  0.0066f), new float3( 0.0041f, 0.0129f, -0.0124f),
        new float3( 0.0191f, 0.0125f, -0.0353f), new float3( 0.0391f, 0.0124f, -0.0525f),
        new float3( 0.0513f, 0.0124f, -0.0716f), new float3( 0.0630f, 0.0122f, -0.0975f),
        new float3( 0.0507f, 0.0119f, -0.1183f), new float3( 0.0409f, 0.0118f, -0.1444f),
        new float3( 0.0259f, 0.0114f, -0.1615f), new float3( 0.0021f, 0.0112f, -0.1749f),
        new float3(-0.0014f, 0.0114f, -0.2032f), new float3( 0.0068f, 0.0113f, -0.2283f),
        new float3( 0.0209f, 0.0107f, -0.2523f), new float3( 0.0272f, 0.0108f, -0.2781f),
        new float3( 0.0229f, 0.0106f, -0.3053f), new float3( 0.0147f, 0.0105f, -0.3316f),
        new float3( 0.0104f, 0.0104f, -0.3571f), new float3( 0.0206f, 0.0105f, -0.3819f)
    };

    private SplineContainer track;
    private Transform[] parts;
    private Vector3[] sizes;
    private float[] behind, half;
    private float length, trainLength, travelled;

    private bool stopped;
    private float throttle = 1f;
    private float ease = 1f;
    private float chugVolume;
    private float locoHalf;

    private void Start()
    {
        track = GetComponent<SplineContainer>();
        track.Spline = new Spline(points, TangentMode.AutoSmooth);
        length = track.CalculateLength();
        if (chug != null) chugVolume = chug.volume;

        MeshFilter[] meshes = train.GetComponentsInChildren<MeshFilter>();
        parts = new Transform[meshes.Length];
        sizes = new Vector3[meshes.Length];
        behind = new float[meshes.Length];
        half = new float[meshes.Length];

        float scale = train.lossyScale.x;
        float front = float.MinValue;
        foreach (MeshFilter m in meshes)
            front = Mathf.Max(front, m.transform.localPosition.x);

        for (int i = 0; i < meshes.Length; i++)
        {
            parts[i] = meshes[i].transform;
            sizes[i] = parts[i].localScale;
            behind[i] = (front - parts[i].localPosition.x) * scale;
            half[i] = meshes[i].sharedMesh.bounds.extents.x * scale;
            trainLength = Mathf.Max(trainLength, behind[i]);
            if (behind[i] == 0f) locoHalf = half[i];
        }
    }

    private void Update()
    {
        float speed = length / seconds;
        UpdateStop();
        travelled = Mathf.Repeat(travelled + speed * ease * Time.deltaTime, length + trainLength + speed * pause);
        Vector3 up = transform.up;

        for (int i = 0; i < parts.Length; i++)
        {
            float middle = travelled - behind[i];
            Vector3 nose = PointAt(middle + half[i]);
            Vector3 tail = PointAt(middle - half[i]);

            parts[i].position = (nose + tail) / 2f;
            parts[i].rotation = Quaternion.LookRotation(up, Vector3.Cross(up, nose - tail));

           
            float edge = Mathf.Min(middle, length - middle) / half[i];
            parts[i].localScale = sizes[i] * Mathf.Clamp01(edge);
        }

        if (lightHolder != null)
        {
            lightHolder.position = PointAt(travelled);
            lightHolder.gameObject.SetActive(travelled > 0f && travelled < length);
        }

        if (front != null)
        {
            // where the locomotive would stand if it braked right now
            float roll = speed * brakeSeconds * (Mathf.Pow(throttle, 3f) - Mathf.Pow(throttle, 4f) / 2f);
            float stop = Mathf.Clamp(travelled + roll, locoHalf, length - locoHalf);
            Vector3 nose = PointAt(stop + locoHalf);
            Vector3 tail = PointAt(stop - locoHalf);

            front.position = (nose + tail) / 2f;
            front.rotation = Quaternion.LookRotation(nose - tail, up);
        }
    }

    private void UpdateStop()
    {
        bool shouldStop = focus != null && view != null && focus.CurrentView == view;

        if (shouldStop != stopped)
        {
            stopped = shouldStop;

            if (stopped)
            {
                if (whistle != null) whistle.Stop();
                if (steam != null) steam.Play();        // arriving
            }
            else
            {
                if (steam != null) steam.Stop();
                if (whistle != null) whistle.Play();    // leaving
            }
        }

        throttle = Mathf.MoveTowards(throttle, stopped ? 0f : 1f, Time.deltaTime / brakeSeconds);
        ease = Mathf.SmoothStep(0f, 1f, throttle);

        if (chug != null)
        {
            chug.volume = chugVolume * ease;
            chug.pitch = Mathf.Lerp(0.6f, 1f, ease);
        }
    }

    private Vector3 PointAt(float distance)
    {
        return track.EvaluatePosition(Mathf.Clamp01(distance / length));
    }
}