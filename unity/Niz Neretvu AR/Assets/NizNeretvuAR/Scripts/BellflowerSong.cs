using System.Collections;
using UnityEngine;

public class BellflowerSong : MonoBehaviour
{
    [SerializeField] private BellflowerNote[] flowers;    // Do, Re, Mi, Fa, So

    private const float Beat = 0.3f;    // seconds

    // "Zvončići": 0 is Do, 4 is So, -1 is a pause
    private static readonly int[] Notes =
    {
        2, 2, 2, -1,   2, 2, 2, -1,   2, 4, 0, 1,   2, -1, -1, -1,
        3, 3, 3, 3,    3, 2, 2, 2,    2, 1, 1, 2,   1, -1, 4, -1
    };

    private Coroutine playing;

    public void Play()
    {
        Stop();
        playing = StartCoroutine(PlayNotes());
    }

    public void Stop()
    {
        if (playing != null) StopCoroutine(playing);
        playing = null;
    }

    private IEnumerator PlayNotes()
    {
        foreach (int note in Notes)
        {
            if (note >= 0) flowers[note].Play();
            yield return new WaitForSeconds(Beat);
        }

        playing = null;
    }
}
