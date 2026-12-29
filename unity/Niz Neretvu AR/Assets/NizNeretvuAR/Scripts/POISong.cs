using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class POISong : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text hint;
    [SerializeField] private string[] seasonHints;

    private const int Summer = 2;
    private BellflowerSong song;

    public void Use(BellflowerSong newSong)
    {
        song = newSong;
        gameObject.SetActive(song != null);
    }

    private void OnEnable()
    {
        SeasonSliderManager.SeasonChanged += ShowSeason;
        ShowSeason(SeasonSliderManager.CurrentSeason);
    }

    private void OnDisable()
    {
        SeasonSliderManager.SeasonChanged -= ShowSeason;
        if (song != null) song.Stop();
    }

    public void Play()
    {
        song.Play();
    }

    private void ShowSeason(int season)
    {
        hint.text = seasonHints[season];
        button.interactable = season == Summer;    // the flowers only sing in Ljeto
        if (season != Summer && song != null) song.Stop();
    }
}
