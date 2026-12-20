# Security Policy

This project is a client-side hack/ESP overlay for Monster Hunter Wilds. It reads game memory, hooks DirectX 11, and injects an overlay window. That comes with real risk — for you and for other players.

## Scope

- **In scope**: memory safety bugs in the loader, signature scanner crashes, overlay drawing out-of-bounds, plugin sandbox escapes, arbitrary code execution via crafted `manifest.json` or pattern files.
- **Out of scope**: bans issued by Capcom, anti-cheat detections, "my account got banned" reports, and anything related to online session behavior. Use this offline / in solo hunts only.

## Reporting

Open a private security advisory on GitHub or mail `security@wilds-esp-overlay.dev`. Please do not file public issues for memory-corruption bugs.

## What we do

- The loader validates plugin manifests and refuses unsigned assemblies unless `--allow-unsigned` is passed.
- Pattern files are parsed with strict bounds checks.
- The overlay never writes to game memory outside of the explicitly documented feature modules (and those are opt-in).

## What we don't do

- We do not bundle anti-cheat bypasses for online play.
- We do not ship a spoofer or HWID changer.
- We do not guarantee undetected status on any patch.

Use at your own risk. This is educational / hobbyist modding software.