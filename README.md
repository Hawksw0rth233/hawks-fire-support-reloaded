# SamSWAT's Fire Support Reloaded

**v0.1.0 · SPT 4.1.6 · Client and server**

Bring a rangefinder into a supported raid and open the gesture menu to request air support or a helicopter extraction. The radial menu shows how many requests you have left and when the next one becomes available.

This is an unofficial SPT 4.1.6 port by **Hawks**, based on SamSWAT's original mod and Arys Reloaded 2.3.4.

## Before you install

- **SPT 4.1.6** with **UnityToolkit** installed. This build was compiled against UnityToolkit 2.0.2.
- **[Arys Reloaded 2.3.4](https://github.com/ArysWasTaken/SamSWAT.FireSupport.ArysReloaded/releases/tag/v2.3.4)** for the five original asset bundles.
- **[Fire Support Reloaded 0.1.0](https://github.com/Hawksw0rth233/hawks-fire-support-reloaded/releases/tag/v0.1.0)** for the updated client and server files.

> **Compatibility** — Tactical Services Control and Fire Support share assets and item IDs. Choose one. This port uses the same plugin ID and folders as Arys Reloaded, so it replaces that version.

## Installation

1. Close the game and the SPT server.
2. Extract the **0.1.0 ZIP** into the SPT folder containing `EscapeFromTarkov.exe`. Merge the `BepInEx` and `SPT_Runtime` folders.
3. Open the **Arys 2.3.4** archive and copy only its `assets` folder into `BepInEx/plugins/SamSWAT.FireSupport.ArysReloaded/`. If you already have these five bundles there, skip this step. Keep the DLLs from 0.1.0.
4. Start the server, then the game.

Your client folder should look like this:

```text
SamSWAT.FireSupport.ArysReloaded/
├── SamSWAT.FireSupport.ArysReloaded.Core.dll
└── assets/content/
    ├── ui/          (3 bundles)
    └── vehicles/    (2 bundles)
```

## In raid

Double-tap **Y** with the default key bindings to open the gesture menu. If the support wheel is missing, check that the plugin is enabled in **F12**, that you brought the rangefinder, and that the map supports air drops. The Ground Zero location with ID `sandbox` is explicitly enabled.

| F12 setting | Default |
| --- | ---: |
| Air support requests per raid | 2 |
| Helicopter extractions per raid | 1 |
| Shared cooldown | 5 minutes |
| Helicopter wait time | 30 seconds |
| Extraction time | 10 seconds |

## Changelog

**0.1.0** brings Arys Reloaded 2.3.4 to SPT 4.1.6, updates the gesture menu and input bindings, migrates server item registration to the 4.1 API, and prevents loading alongside Tactical Services Control.

## Credits and licensing

- **SamSWAT** created [Fire Support](https://sp-mod.com/mod/586/fire-support), licensed under [CC BY-NC 3.0](https://creativecommons.org/licenses/by-nc/3.0/).
- **Arys** maintained [Arys Reloaded](https://github.com/ArysWasTaken/SamSWAT.FireSupport.ArysReloaded/tree/49630158a67f53ad7b613a26bd280aa37fb68c17). The [repository license](https://github.com/ArysWasTaken/SamSWAT.FireSupport.ArysReloaded/blob/49630158a67f53ad7b613a26bd280aa37fb68c17/LICENSE) is CC BY-NC 4.0.
- **Hawks** adapted the client, server and build for SPT 4.1.6. These changes are available under [CC BY-NC 4.0](https://creativecommons.org/licenses/by-nc/4.0/). Credit the authors, identify changes and keep reuse noncommercial.
- The upstream rotor effect credited [AiKodex](https://assetstore.unity.com/packages/tools/integration/simple-spin-blur-202273). This port replaces that script with a new implementation compatible with the existing prefab.
- The original release credits **New World Interactive** for sounds, models and textures from *Insurgency: Sandstorm*. Third-party assets remain subject to their owners' terms and are excluded from this distribution.

## Build from source

Set the environment variable `SPT_ROOT` to the SPT 4.1.6 installation directory with UnityToolkit installed. Run `dotnet build -c Release` with the .NET 10 SDK. The client targets .NET Standard 2.1 and the server targets .NET 10. The five upstream bundles are needed at runtime only.
