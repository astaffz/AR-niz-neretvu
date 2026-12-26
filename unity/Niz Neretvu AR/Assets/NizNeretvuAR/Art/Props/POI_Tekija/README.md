# Blagaj Tekija with the river Buna

Own model, used as a point of interest (POI) in the AR app. No third-party meshes. The hill texture is based on satellite data (see Sources).

| File | What it is |
| --- | --- |
| `sm_blagaj_tekija.fbx` | 18,987 triangles, real metres, about 48 m long, origin at the bottom centre |
| `Textures/t_blagaj_tekija_basecolor.jpg` | 4096 px, building, cliff and bank |
| `Textures/t_blagaj_tekija_normal.png` | 2048 px, building, cliff and bank |
| `Textures/t_blagaj_tekija_foliage_basecolor.png` | 1024 px, leaves, transparency in alpha |
| `Textures/t_blagaj_tekija_water_basecolor.jpg` | 2048 x 1024 px, water |
| `Textures/t_blagaj_tekija_buna_flow.png` | 1024 x 512 px, moving ripples and foam, transparency in alpha |
| `sm_blagaj_tekija_hill.fbx` | 7,967 triangles, hill behind the cliff, shaped to the relief |
| `Textures/t_blagaj_tekija_hill_basecolor.jpg` | 2048 px, hill, made from the relief's satellite texture |
| `sm_blagaj_tekija_buna_spoj.fbx` | 5,234 triangles, joins the Buna to the Neretva: river, banks, rocks and moving foam |
| `Textures/t_blagaj_tekija_buna_spoj_basecolor.png` | 2048 px, smoothness in alpha, land colour from the relief's satellite texture |
| `Materials/m_blagaj_tekija*.mat` | URP Lit: base, foliage (Alpha Clipping 0.4), water, flow (Transparent) |

Source: `blender/assets/sm_blagaj_tekija.blend` → `blender/Export/Model/sm_blagaj_tekija.fbx`.

## In Unity

- Scale 0.0015 makes the model about 7 cm long.
- `sm_blagaj_tekija_hill` goes next to `sm_blagaj_tekija` under `POI_Tekija`, with the same position, rotation and scale.
  It fits only `POI_Tekija` at (0.07, 0.0115, -0.347), rotation Y 172, scale 0.0015. If any of these change, rebuild it.
- `sm_blagaj_tekija_buna_spoj` follows the same rule. It replaces `rijeka_buna` in `reljef_neretva`, which is switched off, and its
  child `sm_blagaj_tekija_buna_spoj_flow` has `BunaFlow` too.
- Add `Scripts/BunaFlow.cs` to the child `sm_blagaj_tekija_buna_flow` so the water runs. `Speed` sets how fast.
- Two empty children mark where the water is loud, for Audio Sources: `audio_buna_vrelo` (spring) and
  `audio_buna_slap` (rapids).

## Sources

- Shape and proportions of the building: 1:50 survey drawings on Archnet, https://www.archnet.org/sites/14915
- Cliff, caves, water, bank and plants: by eye from photographs
- Hill and joining river texture: Sentinel-2 cloudless, https://s2maps.eu by EOX IT Services GmbH (contains modified Copernicus Sentinel
  data 2020), CC BY-NC-SA 4.0. Modified. The hill's shape is invented to join the cliff to the relief.
- The river is narrower than in reality, and the rocky step stands for the low weir further downstream.
