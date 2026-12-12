# SamSWAT's Fire Support Reloaded

**0.1.0 · SPT 4.1.6 · Original edition**

This unofficial port by Hawks brings [SamSWAT’s Fire Support 2.1.0](https://github.com/SamSWAT911/FireSupport/releases/tag/v2.1.0) to SPT 4.1.6. It includes the original support wheel, radio messages and helicopter extraction. The client runs with SPT’s bundled dependencies.

## Installation

1. Close the game and server. If upgrading, move the old `SamSWAT.FireSupport.ArysReloaded` folders out of both `BepInEx/plugins` and `SPT_Runtime/user/mods`. Tactical Services Control conflicts with this mod.
2. Extract the [0.1.0 original edition ZIP](https://github.com/Hawksw0rth233/hawks-fire-support-reloaded/releases/tag/v0.1.0-original) into the folder containing `EscapeFromTarkov.exe`.
3. From [SamSWAT’s original 2.1.0 archive](https://github.com/SamSWAT911/FireSupport/releases/tag/v2.1.0), copy **only** the `SamSWAT.FireSupport/assets` folder into `BepInEx/plugins/SamSWAT.FireSupport/`. Keep the 4.1.6 DLL and server data from step 2.
4. Start the server, then the game.

The client should have three bundles under `assets/content/ui` and two under `assets/content/vehicles`. The original bundles reference `SamSWAT.FireSupport.dll`. Arys bundles use a different assembly and are incompatible.

## In raid

On maps with airdrop points, bring the rangefinder and hold it to use the support wheel in the gesture menu. Double-tap **Y** with default controls. Open **F12** to adjust settings.

| Setting | Default |
| --- | ---: |
| Air support requests | 2 per raid |
| Helicopter extractions | 1 per raid |
| Shared cooldown | 5 minutes |
| Helicopter wait time | 30 seconds |
| Extraction time | 10 seconds |

## Changes

Rebased on SamSWAT 2.1.0. Updated client bindings and server item registration for SPT 4.1.6, removed the UnityToolkit requirement, and added an optional callback for trader integrations.

## Credits and license

**SamSWAT** created [Fire Support](https://sp-mod.com/mod/586/fire-support). **Hawks** adapted the [original code](https://github.com/SamSWAT911/FireSupport/tree/424f6f17b10582e9f3caedd7e54a104c78d094dc) for SPT 4.1.6. The mod and port are available under [CC BY-NC 3.0](https://creativecommons.org/licenses/by-nc/3.0/). Credit the authors, identify modifications and keep reuse noncommercial.

SamSWAT credits New World Interactive for sounds, models and textures from *Insurgency: Sandstorm*. These third-party resources are excluded from the ZIP and retain their original rights. A replacement rotor effect takes the place of the upstream script credited to AiKodex. See [NOTICE](https://github.com/Hawksw0rth233/hawks-fire-support-reloaded/blob/v0.1.0-original/NOTICE.txt).

## Developer notes

Set `SPT_ROOT` to the SPT 4.1.6 folder. Build with the .NET 10 SDK using `dotnet build Client -c Release` and `dotnet build Server -c Release`.

Client GUID is `team.aminus.fire-support-reloaded.client`. Server GUID is `team.aminus.fire-support-reloaded`.

A trader plugin can register one `Func<ESupportType, bool>` with `SamSWAT.FireSupport.SupportMenu.TryRegister`. Keep the delegate instance for `Unregister`. A valid wheel click reaches the handler after the device check and before cooldown or charge checks. Return true to consume it and close the wheel, or false to fall through. A consumed click leaves the native counters untouched. The trader owns payment, limits and any follow-up UI. Schedule UI opening for the next frame. Exceptions are logged and consume the click to avoid duplicate processing.
