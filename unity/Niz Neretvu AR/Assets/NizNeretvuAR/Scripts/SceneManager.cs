using UnityEngine;

public class SceneManager : MonoBehaviour
{
    [SerializeField] private GameObject[] gameScreens;
    [SerializeField] private GameObject firstScreen;
    private void Start()
    {
        Show(firstScreen);
    }
    public void Show(GameObject activeScreen)
    {
        foreach (GameObject screen in gameScreens)
            screen.SetActive(screen == activeScreen);
    }

  
}
