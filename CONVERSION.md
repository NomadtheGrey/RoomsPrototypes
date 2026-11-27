# Conversion log

Status: **not started.**

The as-found Unity 4.x project lives in `old/` (also tagged `as-found` at
the commit that holds it in its original layout). The modern transcription
will be built at this repository root: a fresh current-Unity project whose
assets and scripts are transcribed from `old/` as needed.

Rules of the transcription:

- `old/` is never edited. It is the reference, not a workspace.
- Nothing is copied blindly: each asset or script that crosses over is
  noted here, with anything that was dropped or rewritten and why.
- Done means: opens with zero console errors, the main scene plays,
  and a build runs.

- 2026-11-27 (meta heal) - Generated .meta files with ORIGINAL Unity 4 GUIDs recovered from the Box Library `guidmapper` for 145/145 assets under the root copy's `Assets/` (0 without a recovered GUID; 30 orphan guidmapper entries with no asset in the archive: Assets/Materials/Metal_Aluminum_Anodized.mat, Assets/Materials/Stone_Marble.mat, Assets/Models/Chalice/Materials/Metal_Aluminum_Anodized, Assets/Models/Materials, Assets/Models/Materials/Metal_Aluminum_Anodized.mat, Assets/Models/Materials/Stone_Marble, Assets/Models/Materials/Stone_Marble.mat, Assets/Models/New folder, Assets/Models/Plinth_1, Assets/Models/Plinth_1/Materials/Stone_Marble.mat, Assets/Models/Plinth_1/Plinth_1_marble, Assets/Models/Plinth_1/Plinth_1_marble.fbx, Assets/Models/Plinth_1/Plinth_1_marble/Stone_Marble.jpg, Assets/Models/Plinth_1_Marble/Materials/Stone_Marble, Assets/Models/Plinth_1_marble.fbx, Assets/Models/Plinth_1_marble/Stone_Marble.jpg, Assets/Models/Simple2Rooms/Plinth_1_marble, Assets/Models/Simple2Rooms/Plinth_1_marble.fbx, Assets/Models/Simple2Rooms/Plinth_1_marble/Stone_Marble.jpg, assets/Textures/Metal_Aluminum_Anodized.jpg, assets/Textures/Stone_Marble.jpg, assets/models/E//My Box Files/Models/Rooms1/Plinth/Plinth_1_marble/Stone_Marble.jpg, assets/models/Stone_Marble.jpg, assets/models/Textures/Metal_Aluminum_Anodized.jpg, assets/models/Textures/Stone_Marble.jpg, assets/models/chalice/E//My Box Files/Models/Rooms1/Chalice/Chalice/Metal_Aluminum_Anodized.jpg, assets/models/chalice/Metal_Aluminum_Anodized.jpg, assets/models/chalice/Textures/Metal_Aluminum_Anodized.jpg, assets/models/plinth_1_marble/E//My Box Files/Models/Rooms1/Plinth/Plinth_1_marble/Stone_Marble.jpg, assets/models/plinth_1_marble/Textures/Stone_Marble.jpg). Importer blocks are minimal defaults (folders: folderAsset, scripts: MonoImporter, textures/models/audio: default importer settings), so import settings revert to defaults on first import - the GUIDs are the heal. No .cs files touched, nothing under `old/` touched. To use: pull, delete the local `Library/` folder, reopen in Unity, and count healed vs still-Missing references.
