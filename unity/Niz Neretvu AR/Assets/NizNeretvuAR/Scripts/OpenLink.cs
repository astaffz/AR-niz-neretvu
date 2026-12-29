using UnityEngine;

public class OpenLink : MonoBehaviour
{
    [SerializeField] private string url;

    public void Open() => Application.OpenURL(url);
}
