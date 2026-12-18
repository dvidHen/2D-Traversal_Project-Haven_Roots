# Little Cozy Room

50 cozy home props in the same soft, rounded style as Little Cafe and Little Bakery: furniture, lighting, plants and little decor — with matching rendered icons.

## Package contents

- `3d/glb/` — 50 GLB files with embedded material colors
- `3d/fbx/` — the same 50 models in FBX
- `3d/obj/` — the same 50 models in OBJ, each with its MTL. Keep each OBJ next to its MTL
- `2d/512`, `2d/256`, `2d/128`, `2d/64` — 200 transparent PNG icons rendered from the models, plus a contact sheet
- `manifest.json` — IDs, categories, triangle counts and dimensions

## Import and scale

Units are meters with real-world sizes (sofa about 1.86 m, bed 1.56 × 2.05 m). Origins are at the bottom center. GLB uses Y-up and +Z front. FBX is exported with transforms applied so it imports into Unity at scale 1 without a root rotation. Unity does not read GLB natively; use FBX/OBJ or install glTFast for GLB.

Materials are flat editable colors (no texture maps, no UVs). Models are static, without rigs or animations. 276–4,048 triangles per model. Wall items (clock, frame, mirror, shelf, curtains) have their back at the wall side; walls and floors are not included.

## Verification

All 50 GLBs passed glTF Validator with zero errors and warnings. All 50 models were re-imported into Blender 5.2 in GLB, FBX and OBJ, comparing triangle counts, dimensions, bottom-center origins and material colors. Imported into Unity 6 (6000.5.7f1): all 50 FBX files matched triangle counts, heights and bottom-center origins, with scale 1 and no root rotation. Unreal and Godot have not been tested.

## Production disclosure

Modeled with AI-assisted Blender Python code (Anthropic Claude). Every mesh is built from code-generated shapes. No AI-generated meshes, images or textures and no third-party assets are included. Icons are Blender renders of the included models.

## License

See `LICENSE.txt`. Use in personal and commercial finished projects is permitted. Do not resell or redistribute the asset files themselves.
