# Contributing to wilds-esp-overlay

Thanks for wanting to help the Monster Hunter Wild hack community. This repository is a plugin-host based ESP/wallhack overlay for Monster Hunter Wilds on PC (Steam / Windows 10+).

## Ground rules

- Keep everything modular. The host (`WildsOverlay.Host`) must not know about individual plugins.
- All game-memory access goes through `WildsOverlay.Infrastructure` — no `ReadProcessMemory` calls scattered in plugin code.
- One plugin per folder under `src/Plugins/`. Each plugin ships its own `manifest.json`.
- Do not commit offsets. Offsets live in `patterns/` and are updated per game patch.
- No global state. The registry is the source of truth.

## Building

```
dotnet build WildsEspOverlay.sln -c Release -p:Platform=x64
```

Requires the .NET 8 SDK and the Windows SDK (for D3D11 overlay rendering).

## Adding a plugin

1. Copy `src/Plugins/ExampleEspPlugin` to `src/Plugins/YourPlugin`.
2. Implement `IWildsPlugin` from `WildsOverlay.Contracts`.
3. Add a `manifest.json` with `id`, `displayName`, and supported game versions.
4. Register it in `plugins.lock.json` (or let the loader pick it up from the plugins folder).

## Pull requests

- Include a short description of what the ESP feature does and how it was tested.
- Screenshots of the overlay in the training area are welcome.
- Keep diffs tight. Do not reformat unrelated files.

## Community

Issues and feature requests for new ESP categories (monster part HP, wound tracking, endemic life radar, etc.) are tracked on the issue board.