using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

[RequireComponent(typeof(Slider))]
public class SeasonSliderManager : MonoBehaviour
{
    [SerializeField] private TMP_Text[] labels;
    [SerializeField] private TMP_FontAsset regularFont;
    [SerializeField] private TMP_FontAsset selectedFont;

    public static int CurrentSeason { get; private set; } = 2;
    public static event Action<int> SeasonChanged;

    private Slider slider;
    private void SelectSeason(float value)
    {
        CurrentSeason = Mathf.RoundToInt(value);

        for (int i = 0; i < labels.Length; i++)
        {
            labels[i].font = i == CurrentSeason ? selectedFont : regularFont;
        }
        SeasonChanged?.Invoke(CurrentSeason);
    }
    private void Awake()
    {
        slider = GetComponent<Slider>();    
    }
    private void OnEnable()
    {
        slider.SetValueWithoutNotify(CurrentSeason);
        slider.onValueChanged.AddListener(SelectSeason);
        SelectSeason(slider.value);
    }
    private void OnDisable()
    {
        slider.onValueChanged.RemoveListener(SelectSeason);
    }
   
}
