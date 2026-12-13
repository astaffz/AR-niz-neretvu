# FUNES.WORLD: Old Bridge Mostar

Third-party 3D model used as a point of interest (POI) in the AR app.

|                |                                                                                              |
| -------------- | -------------------------------------------------------------------------------------------- |
| **Model**      | Old Bridge Mostar                                                                            |
| **Source**     | https://funes.world/entities/old-bridge-mostar/models/fttdqxgvd482v0ah3xnarxfn               |
| **Creator**    | FUNES.WORLD Project                                                                          |
| **Licence**    | [CC BY-NC 4.0](https://creativecommons.org/licenses/by-nc/4.0/) (Attribution, NonCommercial) |
| **Downloaded** | 29th of October, 2026                                                                        |
| **Used for**   | Non-commercial student project                                                               |

## Changes

Files renamed to the project's naming convention:

| File                                                                  | Original name                                        |
| --------------------------------------------------------------------- | ---------------------------------------------------- |
| `OldBridgeMostar/sm_funesworld_oldbridgemostar.obj`                   | `OldBridgeMostar from image.obj`                     |
| `OldBridgeMostar/sm_funesworld_oldbridgemostar.mtl`                   | `OldBridgeMostar from image.mtl`                     |
| `OldBridgeMostar/sm_funesworld_oldbridgemostar_f3a80fe2b1.jpg`        | `Old_Bridge_Mostar_from_image_f3a80fe2b1.jpg`        |
| `OldBridgeMostar/sm_funesworld_oldbridgemostar_normal_62e005463e.jpg` | `Old_Bridge_Mostar_from_image_normal_62e005463e.jpg` |

## Cleanup (13th of December, 2026)

The originals above now live in `repo/blender/thirdparty/OldBridgeMostar/` (moved out of the Unity project).
The app uses `blender/assets/sm_stari_most.blend` → `Export/Model/sm_stari_most.fbx`:

- decimated from about 159k to 80k triangles (50%; 10% tore the arch and buildings apart);
- textures resized from 8192 px: base colour to 2048 px, normal to 1024 px (`t_stari_most_*`);
- origin at the bottom centre; real size about 33 × 17.7 × 12.2 m.

## Attribution (in the app's credits)

> "Old Bridge Mostar" 3D model by FUNES.WORLD
> (https://funes.world/entities/old-bridge-mostar), licensed under CC BY-NC 4.0. Modified.
