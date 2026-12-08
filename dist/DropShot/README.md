# DropShot

Native Windows mod manager for **Pure Badminton** (Unity 6 Mono).

## Features

- One-click **profiles** (`Default game` = vanilla, plus custom profiles)
- Install / enable / disable / update / uninstall mods per profile
- Bundled catalog:
  - **BWF Top 20 Singles** — official headshots, rankings in the character UI, tuned stats, hides stock players
  - **AI vs AI Spectator** — watch Quick matches with no human on court
  - Sample players and official circuit tuning packs
- Imports `.dsmod` / `.zip` or a folder with `mod.json`
- Installs **BepInEx 5** + the DropShot plugin into the game

## Download

Grab the latest **DropShot-*.zip** from [Releases](https://github.com/shiv4nk4r/DropShotPureBadminton/releases).

1. Unzip anywhere
2. Run `DropShot.exe`
3. Point it at your Pure Badminton install
4. Create a profile, install mods from the catalog, launch the game

Requires Windows 10/11 and Pure Badminton (verified on 1.3.2 / Unity 6000.3.28f1 Mono).

## Build from source

```powershell
.\build.ps1
```

Run the packaged manager: `dist\DropShot\DropShot.exe`

## Mod format

```
my-mod/
  mod.json
  players.json      (optional)
  tournaments.json  (optional)
  portraits/        (optional PNGs referenced by players.json)
```

Players can override existing ids or set `"createIfMissing": true` to clone a template athlete.
Feature mods can declare `"features": ["ai-spectator"]` (and similar) for plugin-side toggles.
Tournaments currently patch existing event ids (`EnglandOpen`, `IndonesiaOpen`, …).
