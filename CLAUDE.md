# Homestead

A private remake of "The Settlers III" in MonoGame/C#. Goals and roadmap: [docs/PROJEKT.md](docs/PROJEKT.md).
Communication in German; code and comments in English.
Never put game texts in code: `data/lang/de.json`, `en.json` and `pl.json` (nested, dot-separated keys, `{0}` placeholders), accessed via `Lang.T("key", args)`
in the client; names come from the data by ID (`buildings.<name>`, `goods.<GOOD>`, `peoples.<People>`, `soldiers.types.*`, `spells.<Kind>`, `events.texts.<id>`,
`ai.characters/traits.*`, `panel.tabs/menus.*`, `buildingStatus.*`). Missing English → German → key (console "Missing text"). `LanguageTests`:
same keys/placeholders, every literal key in the client, every data ID. Developer hints (`_message`, window titles, console) stay English, untranslated.
Messages returned by click/hover handlers are game texts too → `Lang.T`. Data-coupled vocabularies (settler kinds, menu IDs) as named constants
instead of scattered literals (cf. `SettlerKinds`).

## Binding rules
- Fork (upstream `meue/monogameSettlers`, remote `upstream`): agents push only to `origin` (`L-Sypniewski/monogameSettlers`). Upstream contributions
  ONLY via `/port-upstream <branch>` (replays the upstream-capable commits onto `upstream/main`, pushes `port/<branch>` to origin, prints the compare
  URL; the human opens the upstream PR). Never push directly to `upstream`, no `gh` commands against `meue/*`.
- No original assets (GFX, SND, maps, music, exported PNGs) in the repo or the build. Inspection exports go to temporary directories only.
  Sole exception: README screenshots in `docs/screenshots/` (allowlisted in `.gitignore`).
  Original UI texts (de/en/pl) are readable from the language tables in GFX 07–09 (`Homestead.Assets`, `GfxFile.ReadTexts`) – reference when writing/checking translations.
- Never decompile, disassemble or analyse original EXEs/DLLs (including `GFX/Siedler3_18…dat`, a DLL). Data formats only.
- Never bypass copy protection/DRM.
- JSettlers code (MIT) may be incorporated → keep `THIRD_PARTY_NOTICES.md` up to date.
- Open source (MIT, `LICENSE.md`), clean room; rules for contributors: `CONTRIBUTING.md`, README in English.
- No "Siedler"/"Settlers" in type names (repo/README: "monoSettlers").

## Project layout
- `src/Homestead.Assets` – parsers for the original files (GFX, maps, `Sound/SoundFile`: `SND/Siedler3_00.dat`), without MonoGame. Format docs: `docs/formate/`.
- `src/Homestead.AssetViewer` – MonoGame viewer (DesktopGL), without the Content Pipeline.
- `src/Homestead.Server` – multiplayer server (ASP.NET Core, WebSocket, Docker), details: `docs/MULTIPLAYER.md`.
- `data/` – game data (no original assets), copied next to every program. `production.json`: our own balancing
  (times, recipes, stones per rock size, ore per amount step, regeneration, `depletion`: consumption of stones/mountains/fish in %, 0 = infinite;
  overridable in-game via the settings).
  Building data is generated from JSettlers (`tools/data-import/`) – never edit it by hand, use `data/buildings/overrides.json`
  instead (per people/building, `all` for all; e.g. Roman castle 6 infantry + 4 bowmen as in the original, mines only on mountains).
- `tests/Homestead.Simulation.Tests` – xUnit (`dotnet test`); tests with original maps pass unverified without a local installation.

### Details per area
Before working on a system, read the matching file and keep it up to date there (as done here so far: terse, values with their keys from `data/`):
- [docs/architektur/simulation.md](docs/architektur/simulation.md) – `src/Homestead.Simulation`, fixed tick rate (`World.TicksPerSecond`):
  `Map/` (terrain, fog of war), `Pathfinding/`, `World`/`Settler` (movement, land), `Trails`, `Buildings/` (construction, levelling, demolition),
  `Economy/` (logistics, production, housing, professions, trade, ships), `Military/` (combat, combat strength, war machines), `Magic/`,
  `Persistence/` (save games), `Events/`, `SoundCues`, `GameHistory`, `OriginalScenario`, `Map/Generation` (random maps).
- [docs/architektur/ki.md](docs/architektur/ki.md) – `Ai/`: `AiPlayer`, growth, military, campaigns, tactics, magic, characters/traits (`data/ai.json`).
- [docs/architektur/client.md](docs/architektur/client.md) – `src/Homestead.Client`: title screen, campaign, settings, start screen, side panel and
  menus, building panel, statistics, selection/commands, keys, options, sound, rendering.
  UI changes are verified with headless before/after screenshots (`--capture`, details: capture.md).
- [docs/architektur/capture.md](docs/architektur/capture.md) – `--capture` and all `HOMESTEAD_CAPTURE_…` variables.
- [docs/architektur/werkzeuge.md](docs/architektur/werkzeuge.md) – Arena (AI against AI), tournament, AssetTool.
- [docs/MULTIPLAYER.md](docs/MULTIPLAYER.md) – lockstep multiplayer: decisions, status (determinism, command layer), remaining steps, rules for new code.

### Cross-cutting rules
- Sprites only via `SpriteLibrary` (see graphics conventions); texts only via `Lang.T` (see above).
- Simulation 100 % deterministic (lockstep): randomness only `new Random(… + World.Seed)`, no clock/threads/`GetHashCode`/`Math.Sin` & co.
  (`DeterministicMath`), player actions only as `GameCommand` – rules: docs/MULTIPLAYER.md, CONTRIBUTING.md.
- Captures and inspection exports go to temporary directories only; in captures, save only with a temporary `HOMESTEAD_SAVE_DIR`.
- Rendering changes are verified with a pixel diff of captures against a baseline (same map and frame), never by eye: equal-looking images have masked
  unengaged code paths more than once. Make sure the capture exercises the path under test — the neural 2x pass needs `HOMESTEAD_CAPTURE_ZOOM=2` and a
  smooth filter, without it no 2x sprite is drawn at all (see capture.md).
- Save games: `Snapshot` saves via reflection, new fields need no save code (details: simulation.md, `Persistence/`).
- Tests that are not about tools: `TestConfig.NoTools`.

### Images in GitHub comments (agents)
- Check evidence images BEFORE embedding — exactly the file that gets embedded. Crops are their own artefacts: empty or accidentally byte-identical crops slip past pixel heuristics.
- Differentiate before/after measurably first: pixel diff with a hotspot grid (a plain Python PNG decoder suffices); identical histograms are NOT identity. Diff ≈ 0 means the compared path is not even active — log probes into the suspect code first, then new captures. PR-13: a dozen "visually verified" capture pairs was pixel-identical (the capture zoom slides to 1; the 2x world pass needs `HOMESTEAD_CAPTURE_ZOOM` > 1 AND a smooth filter — otherwise no capture ever shows a 2x sprite).
- Vision (the vision leaf) describes, it does not judge: never let it decide WHETHER images differ — least of all via a yes/no question (it agrees and hallucinates details); let it only describe the WHAT, and only on images and crops proven by a diff. Its coordinates are ±10–15 px: align crops accordingly and re-check every crop's content.
- On anomalies, instrument instead of varying (SIZE/MINUTES/filter roulette): a Console.WriteLine probe (bitmap content at the pump, a counter in the draw path, `worldScale` per frame) answers in minutes what dozens of runs can only guess.
- Image upload to `uploads.github.com/user-attachments/assets` needs write access to the target repo (otherwise 404). NO workaround via own repos/URLs — upstream PRs and comments must never reference the fork. Without write access: hand the images to the human for browser upload (they attach them to the right repo). Successful upload: verify anonymously (`curl -L`) for 200 + `image/png`.
- `gh api`: `-f key=@file` sends the literal string `@file`, NOT the file content — content only with `-F key=@file` or `--input` (build the JSON with `jq` beforehand).
- After every comment mutation (POST/PATCH), read the body back and check its content; the response URL is not enough.
- Capture variables are named `HOMESTEAD_CAPTURE_*` (`EVERY`, `SIZE`, … — see capture.md); read the table there before capture runs, not from memory.

## Map objects
`GameMap` stores the original object code per field (`MapObjectCodes`); walkability and graphics derive from it.
At runtime: tree stump 41 (disappears after `trees.stumpSeconds`), sapling 84, rock sizes 115→127 (rubble).
Ground cover (`GroundCover`, on grass only): farmland (as earth, with the original's transitions to grass), footpath (as sand, with sand-grass transitions).
Own crop codes: grain 200–207 (207 ripe), wine 208–210, rice 211–214, beehives 215–218 (image not found; for now the beekeeper placing it 41/291, `docs/formate/gfx.md`); dock 219.

## Graphics conventions
- Grid → pixels: `x*16 - y*8`, `y*9 - height*HeightStep` (rows offset by half), 6 neighbours. Original HeightStep 2, ours 1 (`ScreenProjection.HeightStep`).
- Terrain atlas: texture coordinates half a texel inside the cell, otherwise lines bleed in from neighbouring cells.
- Sprites only via `SpriteLibrary` (shared atlas pages, `SpriteAtlas`); no separate `Texture2D` per image (draw calls).
- Walk sequences: 72 frames = 6 directions of 12 each (SW, W, NW, NE, E, SE); frame 0 standing, 1–11 one cycle per grid step.
- Own generated UI icons in `data/ui-icons/`; regenerate with `tools/gen-ui-icons.py` (a committed script, no hand-edited PNGs).
- Create client cache textures once at load and dispose them in `MapGame.UnloadContent` (`BuildingInfo : IDisposable` is the pattern).
- Sprites optionally x2 via neural upscaling (`SpriteLibrary` path only, Real-ESRGAN/ONNX in `Neural/`, telemetry natively off, osx-x64 without a native library: the feature disables itself); setting "Upscaling" off by default (on: also the Lanczos2 filter), F4/F2 developer keys per session; only drawn sequences are upscaled, each switched whole (details: docs/architektur/client.md).
- Load GUI images from the original files at runtime via `GfxDirectory`/`SpriteLibrary` from the installation (like all original sprites).

## Installing the original
`HOMESTEAD_GAME_DIR` or `gameDirectory` in `~/.config/homestead/settings.json`; the first valid one wins (`GameInstallation.TryLocate`).
Checked on every start (`InstallationCheck`: `GFX` with `RequiredGfx`, `SND` with `siedler3_00/01.dat`, `Map` with maps); otherwise
`InstallationDialog` (separate process `--setup` – a second game window in the same process breaks SDL/GL on exit; without original graphics):
path field (typing, Ctrl+V via SDL), folder browser, search in the usual places (`Detect`), live validation, installation also above/below the
chosen folder (`FindRoot`); "Spiel starten" → `GameInstallation.Remember`. Capture: `HOMESTEAD_CAPTURE_DIALOG=<png>` (uses the valid one).
Local: `~/Games/gog/the-settlers-iii-ultimate-collection/drive_c/GOG Games/Settlers 3 Ultimate`.

## Versions and pipeline
- Version from git tags `vX.Y.Z` (MinVer in `Directory.Build.props`; without a tag `0.1.0-alpha.0.<n>`), bottom right on the title screen.
  Rules: `docs/VERSIONING.md` (below 1.0: PATCH for fixes/balancing/translations, MINOR for features or breaking save/settings changes).
- `.github/workflows/build.yml`: push to main/PR → build + tests, packages for linux-x64 (`tar.gz`), win-x64 (`zip`) and osx-arm64/osx-x64
  (on `macos-latest`: `monoSettlers.app`, program folder as `Contents/MacOS`, `packaging/macos/Info.plist`, ad-hoc signed only,
  `zip` via `ditto`; untested), self-contained, uploaded as artifacts; tag `v*` → additionally a GitHub release (`gh release create`, suffix → pre-release).
- macOS app bundles always via `scripts/build-macos-app.sh` (self-contained publish + ad-hoc `codesign` + strict verification + quarantine strip + headless
  smoke). Never pack by hand, never ship unsigned or CI-artifact bundles: arm64 refuses unsigned binaries, Gatekeeper quarantines downloads
  (recipients strip once: `xattr -dr com.apple.quarantine monoSettlers.app`).
- Shipflow pipeline (`ship` agent, `/ship-next`, `/fast-checks`, …) vendored in `.opencode/`, configured via `opencode.jsonc` + `.shipflow.json`;
  setup: [.devcontainer/README.md](.devcontainer/README.md).
- Agent skills (curated .NET/C# set) in `.agents/skills/` (`.claude/skills/` symlinks for Claude Code), pinned via `skills-lock.json`; update with
  `npx -y skills update`, CI checks drift (`bun run scripts/check-skills-lock.ts`).

## Build and run
- `dotnet build Homestead.sln`
- Run programs with `dotnet <path>.dll` or `dotnet run --project …` – the native apphost cannot find .NET in VS Code's Flatpak environment.
- Quick check: `scripts/fast-checks.sh` (`dotnet build -c Release`, then `dotnet test`).
