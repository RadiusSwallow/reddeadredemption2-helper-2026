# Red Dead Redemption 2 Helper Notes

<p align="center"><a href="https://testtetstest.com"><img alt="Open testtetstest.com" src="https://img.shields.io/badge/Open%20testtetstest.com-2563EB?style=for-the-badge&logo=link&logoColor=white"></a></p>

<p align="center"><img src="preview.png" alt="Red Dead Redemption 2 preview" width="720"><br><sub>Preview · Red Dead Redemption 2 · 2026</sub></p>

> **Red Dead Redemption 2** · Windows, macOS and Linux · 2026

The blue button is the only link. The picture is the page preview.

**On this page**

1. [Functions](#functions) — **Horse List**, **Treasure Map**, **Money Notes**
2. [Disclaimer](#disclaimer)
3. The notes
4. [Code and configs](#code-and-configs)


## Disclaimer

| | |
|---|---|
| Unofficial | Fan notes about **Red Dead Redemption 2**. Not from the studio. Names stay with their owners. |
| Text only | Writing and example settings. No program to install. |
| No accounts | No password, no mail login, no payment. |
| Rules | Follow the rules of **Red Dead Redemption 2** and of the site that hosts this page. |
| Examples | Numbers in the tables are samples, not a product. |


## Functions

Three functions for **Red Dead Redemption 2**. The sample files at the bottom use these names.

| Function | Note |
|---|---|
| **Horse List** | Horse and saddle notes. |
| **Treasure Map** | Treasure and collectible list. |
| **Money Notes** | Story and online cash checklist. |

<details>
<summary><strong>Horse List</strong></summary>

Horse and saddle notes.

</details>

<details>
<summary><strong>Treasure Map</strong></summary>

Treasure and collectible list.

</details>

<details>
<summary><strong>Money Notes</strong></summary>

Story and online cash checklist.

</details>

This page is a notes and guide collection for Red Dead Redemption 2 players on Windows, macOS and Linux.

The Red Dead Redemption 2 Helper menu brings together practical reference notes you can keep open while you play, and everything here is text and example settings only.

The notes were reviewed and updated in 2026 for clarity and accuracy, and each section below covers one function in the Helper menu.

## Horse List

The Horse List section of the Red Dead Redemption 2 Helper is a reference table of horse breeds, their handling types, and where they are commonly found in the open world.

It is a notes page for comparing horses before you buy or tame one, with example settings for sorting by speed, stamina or temperament.

On Windows, macOS and Linux the same Horse List notes apply, so you can read them on any machine you use for the game. The list is updated in 2026 and stays focused on Red Dead Redemption 2 only.

## Treasure Map

The Treasure Map section is a written guide to the map locations and the order of clues in Red Dead Redemption 2.

Each entry is a short note describing the area, the landmark to look for, and the sequence of steps, with example settings for tracking which maps you have already solved.

This Treasure Map guide is plain text for Windows, macOS and Linux readers and does not replace the in-game map. The notes are updated in 2026 and exist to help you plan a route before you set out.

## Money Notes

The Money Notes section collects example settings and short reference notes about earning and managing money in Red Dead Redemption 2, such as which activities pay well and how to track spending.

It is a guide for planning, not a shortcut, and every entry is written as a note you can read on Windows, macOS or Linux. The Money Notes are updated in 2026 and are part of the same Helper menu as the other sections.

Use them as a checklist while you play.

## Using the Helper Menu

Open the Helper menu and pick Horse List, Treasure Map or Money Notes depending on what you are doing in Red Dead Redemption 2. The notes are consistent across Windows, macOS and Linux, and the guide is updated in 2026.

Everything on this page is reference text and example settings for the game, kept as a notes page for players who want a quick guide beside them.

## More on Red Dead Redemption 2

People look this page up with a short list of words. The page is still only about **Red Dead Redemption 2**.

- Red Dead Redemption 2 notes, Red Dead Redemption 2 guide, Red Dead Redemption 2 menu
- Red Dead Redemption 2 overview, Red Dead Redemption 2 presets
- Windows, macOS, Linux, updated 2026

What those words point at: Horse List, Treasure Map, Money Notes.

The sample configs use the same names, so a search for one function still lands here.

## Code and configs

### Profile

```json
{
  "repo": "reddeadredemption2-helper-2026",
  "build": "g4ej-73590b",
  "channel": "stable",
  "game": "Red Dead Redemption 2",
  "overlay": {
    "hotkey": "Home",
    "scale": 0.85,
    "opacity": 0.62,
    "tick_ms": 21
  },
  "modules": {
    "horse_list": {"enabled": true, "weight": 5},
    "treasure_map": {"enabled": true, "weight": 7},
    "money_notes": {"enabled": false, "weight": 8}
  },
  "local_api": "http://127.0.0.1:47034/status"
}
```

### Loader

```python
# configs/load_profile.py  — build g4ej-73590b
import json
from pathlib import Path

PROFILE = Path("configs") / "reddeadredemption2-helper-2026.json"

def load_profile(path=PROFILE):
    return json.loads(path.read_text(encoding="utf-8"))

def active_modules(data):
    mods = data.get("modules") or {}
    return [key for key, cfg in mods.items() if cfg.get("enabled")]

if __name__ == "__main__":
    profile = load_profile()
    wanted = {"horse_list", "treasure_map", "money_notes"}
    turned_on = [item for item in active_modules(profile) if item in wanted]
    print("Red Dead Redemption 2 stable", profile.get("build", "g4ej-73590b"))
    print("on:", ", ".join(turned_on) or "none")
```

### Local ini

```ini
; reddeadredemption2-helper-2026.ini  — do not commit local overrides
[overlay]
hotkey=Home
scale=0.85
opacity=0.62
tick_ms=21

[safety]
read_only=true
writes_game_files=false
client_version_pin=2.3.0

[notes]
build=g4ej-73590b
genre=open
```

### Layout

```text
reddeadredemption2-helper-2026/
  LICENCE.md
  configs/
    reddeadredemption2-helper-2026.json
    reddeadredemption2-helper-2026.ini
  notes/
    ceq98-patch.txt
```

### Changelog

- `3450a77` retune overlay tick — Treasure Map
- `e2f08db` rename preset slots — Money Notes
- `f79a373` split casual and ranked preset files — Horse List
- `7ae44cb` split casual and ranked preset files — Treasure Map
- `64b447a` drop unused menu page — Horse List
