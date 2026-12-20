# wilds-esp-overlay

<p align="center"><img src="docs/screenshots/wilds-esp-overlay-main.png" alt="wilds-esp-overlay v0.4" width="100%" /></p>
<p align="center"><sub>A tiny black panel floating in the corner of the hunt: attach status on top, six bracketed checkboxes for boxes, bars, distance and dumps, a hotkey legend, and </sub></p>

**wilds-esp-overlay** is a standalone Windows overlay for Monster Hunter Wilds that draws ESP boxes, health bars, and monster stamina indicators on top of the game window. It reads entity positions from the process memory and renders them through a transparent DirectX 11 layer that does not inject into the game. Works on the current Steam build.

![Platform](https://img.shields.io/badge/platform-Windows-blue)
![License](https://img.shields.io/badge/license-MIT-lightgrey)
![Status](https://img.shields.io/badge/status-active-brightgreen)

- [Download](#download)
- [Features](#features)
- [Requirements](#requirements)
- [Installation](#installation)
- [Usage](#usage)
- [Configuration](#configuration)
- [Links](#links)
- [Building from source](#building-from-source)
- [Roadmap](#roadmap)
- [Disclaimer](#disclaimer)
- [License](#license)
- [Contributing](#contributing)

## Download

All downloads are published on the official page.

**../../releases/latest**

1. Open the releases page.
2. Download the latest `.zip` archive.
3. Extract the archive and run the `.exe` as administrator.

> [!NOTE]
> The page always points to the latest stable build. Third-party mirrors may be unsafe.

**[Download the latest version](../../releases/latest)**

## Features

- **ESP boxes** drawn for monsters and small endemic life, color-coded by category, rendered on a transparent layered window.
- **Health and stamina bars** for large monsters, read from the monster struct offsets patched per game update.
- **Distance readout** in meters next to each box, computed from the player camera origin stored at the known pointer chain.
- **Entity filter list** in `config.json` limits which species and ranges are drawn.
- **Part break indicators** mark unbroken monster parts, default off.
- **Overlay visibility toggle** via a global hotkey (F8 by default), hides everything without closing the process.
- **Menu panel** opens with Insert, sits in the top-left of the overlay, click-through disabled while open.
- **Memory map polling** at a 16 ms interval so boxes track movement without touching the game loop.
- **Dumps the entity table** to `entities.txt` on F9 for offset work after a patch.
- **External overlay mode** — no DLL is loaded into the game process; the tool attaches read-only and draws in its own window.
- Writes a crash log to `%LOCALAPPDATA%\wilds-esp-overlay\` with the failing offset and last read address.

> [!WARNING]
> Use this panel at your own risk. Online play can result in bans; play offline or in a private session.

## Requirements

- Windows 10 or 11, 64-bit.
- Administrator rights (needed to open the game process handle).
- DirectX 11 runtime and the latest VC++ 2015–2022 x64 redistributable.
- Monster Hunter Wilds running in **borderless windowed** mode; exclusive fullscreen is not supported.

## Installation

1. Open the releases page.
2. Download the latest `.zip`.
3. Extract it to any folder outside the game directory.
4. Right-click the `.exe` and choose Run as administrator.
5. Follow the prompts on the overlay menu.

## Usage

1. Launch Monster Hunter Wilds in borderless windowed mode.
2. Run the `.exe` as administrator.
3. Wait for the status line to show `attached`.
4. Press Insert to open the menu and select which filters to draw.
5. Press F8 to toggle the overlay, F9 to dump the entity table.
6. Close the overlay process before switching to another game.

```text
wilds-esp-overlay v0.4   [attached: pid 18840]

[ ] Monster boxes        [x] Health bars
[ ] Small endemic life   [x] Distance readout
[ ] Part break markers   [ ] Dump on F9

Hotkeys: Insert menu   F8 toggle   F9 dump

[ APPLY ]  [ EXIT ]
```

## Configuration

Settings are stored in `config.json` next to the executable.

```json
{
  "hotkey_toggle": "F8",
  "hotkey_menu": "Insert",
  "poll_interval_ms": 16,
  "max_distance": 120,
  "draw_health_bars": true,
  "draw_small_life": false,
  "render_scale": 1.0
}
```

## Links

- Downloads: [../../releases/latest](../../releases/latest)
- Source code: https://github.com/kirtiiii14-oss/wilds-esp-overlay
- Issue tracker: https://github.com/kirtiiii14-oss/wilds-esp-overlay/issues

## Building from source

Source is published for transparency; end users should use the ready build.

```bash
git clone https://github.com/kirtiiii14-oss/wilds-esp-overlay.git
cd wilds-esp-overlay
msbuild wilds-esp-overlay.sln /p:Configuration=Release /p:Platform=x64
```

## Roadmap

- [x] External overlay mode with no DLL injection
- [x] Health and stamina bar rendering for large monsters
- [x] Entity dump command for offset work
- [ ] Offset scan recovery after game patches (manual dump only right now)
- [ ] Filter presets loadable from a named file
- [ ] Reduce per-frame memory reads when the player camera is idle
- [ ] Not planned: aimbot or input spoofer features. This project is read-only and does not modify game state.

## Disclaimer

Provided as is, no warranty expressed or implied. The tool reads process memory and does not write to the game, but the user is responsible for how it is used. Do not use in online multiplayer sessions where cheating rules apply. Expect it to break after game patches and require updated offsets.

## License

MIT License — see the LICENSE file.

**[Download the latest version](../../releases/latest)**

## Contributing

Open an issue before a pull request so we can agree on the approach. Match the existing code and commit style.