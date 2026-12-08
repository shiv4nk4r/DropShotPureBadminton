# DropShot

Native Windows mod manager for **Pure Badminton** (Unity 6 Mono).

## Features

- One-click **profiles** (`Default game` = vanilla, plus custom profiles)
- Install / enable / disable mods per profile
- Bundled catalog with sample players and circuit tuning
- Imports `.dsmod` / `.zip` or a folder with `mod.json`
- Installs **BepInEx 5** + the DropShot plugin into the game

## Build

```powershell
.\build.ps1
```

Run the packaged manager:

`dist\DropShot\DropShot.exe`

Verified against Pure Badminton 1.3.2 (Unity 6000.3.28f1 Mono): BepInEx loads DropShot, Profile 1 created 3 sample players and patched 12 tournaments.

## Mod format

```
my-mod/
  mod.json
  players.json      (optional)
  tournaments.json  (optional)
```

Players can override existing ids or set `"createIfMissing": true` to clone a template athlete.
Tournaments currently patch existing event ids (`EnglandOpen`, `IndonesiaOpen`, …).
