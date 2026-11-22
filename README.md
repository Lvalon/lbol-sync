# LBoL data mirror

Game data from **Touhou: Lost Branch of Legend** (LBoL), extracted from the game itself: textures, card faces, config tables, localization, dialogue and decompiled code. The history holds 93 public Steam builds, from 1.0.17 (2022-08-18) to 1.8.1.11075 (2026-09-26), oldest first. Each build is one commit, dated with the build's date, and one tag.

## Tags

Each tag is `v<game version>-m<Steam manifest ID>`, for example `v1.8.1.11075-m5579632915737961648`. Some game versions shipped as more than one build (for example 1.1.17 has five), so the game version alone does not name a build; the manifest ID does.

The tags use Steam manifest IDs because each old build was downloaded from Steam by its depot manifest. A build's Steam build ID is not known that way, so the `Steam build ID` line of `version_log.txt` and the `build` key of `changes/<tag>.json` are empty in this history. The manifest ID is in `version_log.txt` as `Steam manifest`.

## Browse and compare

Browse a build by checking out its tag, or by picking the tag in GitHub's branch and tag menu:

```
git checkout v1.8.1.11075-m5579632915737961648
```

Compare two builds:

```
git diff --stat v1.8.1.11074-m1813706228129226093 v1.8.1.11075-m5579632915737961648
git diff v1.8.1.11074-m1813706228129226093 v1.8.1.11075-m5579632915737961648 -- config/
```

`git tag --list` lists every build.

## Layout

| Path | What it holds |
|---|---|
| `version_log.txt` | Game version, Steam build ID (empty here), Unity version, sync date, the tool versions used, Steam manifest ID and build date |
| `changes/<tag>.json` | What changed in this build against the one before; one file per build |
| `assets/` | Every texture in the game, in the folder structure of the asset rip (`AA/`, `Resources/`, `Texture2D/`) |
| `assets/card-art-adjusted/` | Each card art resized to exactly 743:512 (the longer side is shrunk; nothing is cropped or upscaled) |
| `card/` | Every card face as the game draws it, in English: `<Name>.webp`, upgraded `<Name>+.webp` |
| `card/index.json` | For each card ID, its `face` and `upgraded` image paths |
| `config/` | Every config table as JSON |
| `src/` | `LBoL.Base`, `LBoL.ConfigData`, `LBoL.Core`, `LBoL.EntityLib` and `LBoL.Presentation`, decompiled to C# |
| `loc/` | The game's localization files, exactly as shipped, one folder per language |
| `dialogue/` | Every event's dialogue as a Yarn script, with English text |

Each `changes/<tag>.json` has these keys:

| Key | Value |
|---|---|
| `version` | The game version |
| `build` | The Steam build ID (empty in this history) |
| `previous` | The tag it is compared with; `null` for the first build |
| `entities` | Per kind (`Card`, `Achievement`, ...): `added` and `removed` IDs, and `changed`, which maps an ID to each changed field with its `[old, new]` values. Entities come from `config/<Kind>Config.json` and `loc/<lang>/<Kind>.yaml`, compared by ID |
| `files` | Repo paths `added`, `changed`, `removed`, and `renamed` as `[old, new]` pairs |

Images are **lossless WebP**: each decodes to exactly the pixels in the game. A few that WebP can't hold exactly stay PNG.

## Permission

All game content belongs to Alioth Studio, and Touhou Project to ZUN (Team Shanghai Alice). The assets are published with the LBoL developers' approval, as for the LBoL Miraheze wiki, and the decompiled code with their approval for modding purposes. No licence is granted beyond that.
