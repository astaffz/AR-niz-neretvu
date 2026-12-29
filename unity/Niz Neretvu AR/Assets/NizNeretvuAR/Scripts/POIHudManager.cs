using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class POIHudManager : MonoBehaviour
{
    [SerializeField] private SceneManager screens;
    [SerializeField] private GameObject mainHUD;
    [SerializeField] private GameObject poiHUD;
    [SerializeField] private GameObject fishingHUD;

    [Header("Scroll")]
    [SerializeField] private RectTransform scroll;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text description;
    [SerializeField] private Image picture;
    [SerializeField] private POISound sound;
    [SerializeField] private POIVideo video;
    [SerializeField] private GameObject seasonSlider;
    [SerializeField] private POISong song;

    private POIFocus focus;
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        if (!TryGetComponent(out canvasGroup))
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        POIFocus.FocusChanged += LockScreens;
        POIFocus.MoveFinished += ShowPOI;
    }

    private void OnDisable()
    {
        POIFocus.FocusChanged -= LockScreens;
        POIFocus.MoveFinished -= ShowPOI;
    }

    private void LockScreens(POIFocus changedFocus)
    {
        canvasGroup.interactable = false;
    }

    private void ShowPOI(POIFocus changedFocus)
    {
        canvasGroup.interactable = true;
        focus = changedFocus;
        Transform view = focus.CurrentView;
        POIInfo info = view != null ? view.GetComponent<POIInfo>() : null;

        if (info == null)
        {
            screens.Show(mainHUD);
            return;
        }

        if (info.opensFishingGame)
        {
            screens.Show(fishingHUD);
            return;
        }

        Fill(info);
        screens.Show(poiHUD);
    }

    private void Fill(POIInfo info)
    {
        title.text = info.title;
        description.text = info.text;

        picture.sprite = info.picture;
        picture.gameObject.SetActive(info.picture != null);

        sound.Use(info.sounds);
        video.Use(info.video);
        scroll.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, info.scrollWidth);
        scroll.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, info.scrollHeight);
        seasonSlider.SetActive(info.showSeasons);
        song.Use(info.song);
    }

    public void Back()
    {
        focus.Back();
    }
}
