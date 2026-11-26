# RoomsPrototypes — ARCHIVE, as found

**Status: archived exactly as recovered. Not converted to a modern Unity.**

## Provenance

Recovered from Adam Bailey's Box account (`Unity Projects/RoomsPrototypes`)
on 2026-11-26 and uploaded file-for-file. Every file's SHA was verified
against the downloaded copy after the push. The first commit in this repo
is the project exactly as it sat in Box; this README arrived in a later
commit and is one of only two files here that aren't original (the other
is `.gitignore`).

## Dating

Unity 4.x era, by the project's own evidence: UnityScript (`.js`) files —
discontinued in 2018 — Visual Studio 2008-format solution files, and no
`ProjectVersion.txt`, which this era of Unity didn't write.

## What it is

Early scaffolding for picking things up in rooms — the detection half
of the idea, honestly mid-sentence:

- `PickUpItems.cs` watches its trigger volume and, when something
  enters, raycasts forward to identify it, filling public debug fields
  (`colliderGOName`, `colliderItemName`, `debugHelper`) so the author
  could watch the detection work in the inspector.
- `Item.cs` is the marker those items were meant to carry — currently
  an empty template, and the pickup list in `PickUpItems` is declared
  but never filled. The taking of the item was still to come.
- Models, Prefabs, one scene (`Prototyping.unity`), and Unity's
  Standard Assets round out the workbench.

132 files, ~14 MB.

## What was left behind

Regenerable bulk was not archived: `Library/`, `obj/`, `Temp/`, and the
ReSharper cache folder. The `.csproj` and `.sln` files ARE committed,
deliberately — they're part of the as-found state.

## Conversion

Not attempted. Opening this in a modern Unity would auto-upgrade the
project format, but the UnityScript files would need rewriting in C#
by hand. That is a separate project, for another day.
