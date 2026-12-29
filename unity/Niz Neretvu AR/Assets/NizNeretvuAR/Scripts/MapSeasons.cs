using System;
using System.Collections.Generic;
using UnityEngine;

public class MapSeasons : MonoBehaviour
{
    [Serializable]
    private class SeasonTextures
    {
        public Texture[] textures;                          // 0 Zima, 1 Proljeće, 2 Ljeto, 3 Jesen
        [NonSerialized] public List<Material> materials;    // filled in Awake
    }

    private const int Summer = 2;
    private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

    [SerializeField] private SeasonTextures[] sets;
    [SerializeField] private MeshFilter[] bells;            // the five bellflower objects
    [SerializeField] private Mesh[] heads;                  // same order as the textures
    [SerializeField] private GameObject summerMi;           // the original, summer only
    [SerializeField] private GameObject seasonMi;           // the copy, every other season

    private void Awake()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);

        foreach (SeasonTextures set in sets)
            set.materials = FindMaterials(renderers, set.textures[Summer]);
    }

    private List<Material> FindMaterials(Renderer[] renderers, Texture summerTexture)
    {
        List<Material> found = new List<Material>();

        foreach (Renderer r in renderers)
        {
            if (r.transform.IsChildOf(summerMi.transform)) continue;    // the original keeps its own materials

            Material[] originals = r.sharedMaterials;

            for (int i = 0; i < originals.Length; i++)
            {
                Material original = originals[i];
                if (original == null || !original.HasTexture(BaseMap)) continue;

                if (original.GetTexture(BaseMap) == summerTexture)
                    found.Add(r.materials[i]);
            }
        }

        return found;
    }

    private void OnEnable()
    {
        SeasonSliderManager.SeasonChanged += ShowSeason;
        ShowSeason(SeasonSliderManager.CurrentSeason);
    }

    private void OnDisable()
    {
        SeasonSliderManager.SeasonChanged -= ShowSeason;
    }

    private void ShowSeason(int season)
    {
        foreach (SeasonTextures set in sets)
            foreach (Material material in set.materials)
                material.SetTexture(BaseMap, set.textures[season]);

        foreach (MeshFilter bell in bells)
        {
            bell.sharedMesh = heads[season];

            foreach (Transform part in bell.transform)
                part.gameObject.SetActive(season == Summer);
        }

        summerMi.SetActive(season == Summer);
        seasonMi.SetActive(season != Summer);
    }
}
