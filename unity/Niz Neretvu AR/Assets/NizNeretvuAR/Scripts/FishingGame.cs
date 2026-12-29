using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FishingGame : MonoBehaviour
{
    [SerializeField] private POIHudManager hud;    // Canvas

    [Header("Steps")]
    [SerializeField] private GameObject findStep;
    [SerializeField] private GameObject caughtStep;
    [SerializeField] private GameObject keptStep;
    [SerializeField] private GameObject freedStep;

    [Header("Fish")]
    [SerializeField] private Image mehkousna;
    [SerializeField] private Image[] otherFish;     // the two wrong ones
    [SerializeField] private Sprite[] smallMouth;   // brown, green, grey
    [SerializeField] private Sprite[] bigMouth;     // the same order
    [SerializeField] private Image caughtFish;

    [Header("Message")]
    [SerializeField] private TMP_Text message;
    [SerializeField] private string startMessage = "Dodirni pravu ribu.";
    [SerializeField] private string wrongMessage = "Nije ta. Pogledaj joj usta.";

    [Header("Swimming away")]
    [SerializeField] private float swimDistance = 480f;
    [SerializeField] private float swimSeconds = 1.4f;

    public const string StickerKey = "Sticker_Mehkousna";

    private readonly Vector2[] spots = new Vector2[3];
    private readonly int[] colors = { 0, 1, 2 };

    private void OnEnable()    // every visit starts from the beginning
    {
        message.text = startMessage;
        MixFish();
        ShowStep(findStep);
    }

    private void MixFish()
    {
        // one fish per row so they never overlap, with the middle one on the opposite side
        bool startLeft = Random.value < 0.5f;
        for (int i = 0; i < spots.Length; i++)
        {
            bool left = (i % 2 == 0) == startLeft;
            float x = (left ? 125f : 331f) + Random.Range(0f, 90f);
            spots[i] = new Vector2(x, -254f - 95f * i);
        }

        Shuffle(spots);
        Shuffle(colors);

        Place(mehkousna, smallMouth[colors[0]], spots[0]);
        for (int i = 0; i < otherFish.Length; i++)
            Place(otherFish[i], bigMouth[colors[i + 1]], spots[i + 1]);

        caughtFish.sprite = mehkousna.sprite;    // she keeps her colour after the catch
    }

    private void Place(Image fish, Sprite sprite, Vector2 spot)
    {
        fish.sprite = sprite;
        fish.rectTransform.anchoredPosition = spot;

        float direction = Random.value < 0.5f ? -1f : 1f;    // -1 looks right
        fish.rectTransform.localScale = new Vector3(direction, 1f, 1f);
    }

    private static void Shuffle<T>(T[] items)
    {
        for (int i = items.Length - 1; i > 0; i--)
        {
            int other = Random.Range(0, i + 1);
            T swapped = items[i];
            items[i] = items[other];
            items[other] = swapped;
        }
    }

    private void ShowStep(GameObject step)
    {
        findStep.SetActive(step == findStep);
        caughtStep.SetActive(step == caughtStep);
        keptStep.SetActive(step == keptStep);
        freedStep.SetActive(step == freedStep);

        caughtFish.rectTransform.anchoredPosition = Vector2.zero;
        caughtFish.gameObject.SetActive(step == caughtStep || step == freedStep);
    }

    public void WrongFish() { message.text = wrongMessage; }
    public void Catch() { ShowStep(caughtStep); }
    public void Keep() { ShowStep(keptStep); }
    public void Back() { hud.Back(); }

    public void Release()
    {
        PlayerPrefs.SetInt(StickerKey, 1);    // saved before she swims, so leaving early can't lose it
        PlayerPrefs.Save();

        ShowStep(freedStep);
        StartCoroutine(SwimAway());
    }

    private IEnumerator SwimAway()
    {
        float progress = 0f;
        while (progress < 1f)
        {
            progress += Time.deltaTime / swimSeconds;
            caughtFish.rectTransform.anchoredPosition = Vector2.left * swimDistance * progress * progress;
            yield return null;
        }
        caughtFish.gameObject.SetActive(false);
    }
}
