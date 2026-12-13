# AR-niz-neretvu
Niz Neretvu: Interaktivna AR mapa endema Hercegovine. Projekat za kurs "Računarska grafika" na Elektrotehničkom fakultetu Univerziteta u Sarajevu

## Renderi

### Zvončić (*Campanula hercegovina*)

Model u Blenderu 3.0 (Cycles), studijsko osvjetljenje:

![Zvončić, studijski render](blender/Export/Renderi/render.png)

Isti model ukomponovan u fotografiju stijene (Compositor, Alpha Over):

![Zvončić na stijeni](blender/Export/Renderi/render-bg.png)

## Struktura repozitorija

```
blender/
  Export/        gotovi izvozi: Model/ (.blend + .fbx), Teksture/, Renderi/
  assets/        radni .blend fajlovi (zvončić, reljef, očišćeni modeli trećih strana sm_*)
  textures/      teksture koje koriste radni .blend fajlovi
  thirdparty/    originalni preuzeti modeli, nepromijenjeni, s README licencom
  references/    referentne fotografije
unity/
  Niz Neretvu AR/   Unity 6 projekat (URP)
    Assets/NizNeretvuAR/
      AR/              referentna slika + biblioteka
      Art/             Reljef, Zvoncic, Stijena, Props/POI_*, Props/EDUTAINMENT_*
      Media/           Video, Images, Audio (sadržaj POI-ja)
      Prefabs/, Scenes/, Scripts/, UI/
      Credits.md       sve zasluge za modele i podatke
```

## Izvori podataka za reljef

- Satelitski snimak: Sentinel-2 cloudless – s2maps.eu by EOX IT Services GmbH (contains modified Copernicus Sentinel data 2020), CC BY-NC-SA 4.0
- Visine: Terrain Tiles on AWS (Mapzen), zasnovano na SRTM
- Rijeka i pruga: © OpenStreetMap contributors (ODbL)
