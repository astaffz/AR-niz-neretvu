using UnityEngine;


[RequireComponent(typeof(Renderer))]
public class BunaFlow : MonoBehaviour
{
    [Tooltip("Texture repeats per second. One repeat is 11 m of river, or 5 m of rapids.")]
    [SerializeField] private float speed = 0.08f;

    private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
    private Material material;
    private float offset;

    private void Awake()
    {
        material = GetComponent<Renderer>().material;
    }

    private void Update()
    {
        offset = Mathf.Repeat(offset - speed * Time.deltaTime, 1f);
        material.SetTextureOffset(BaseMap, new Vector2(offset, 0f));
    }

    private void OnDestroy()
    {
        Destroy(material);
    }
}
