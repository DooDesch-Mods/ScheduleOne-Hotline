# Hotline - One Hotkey for Every Mod's HUD

> ⚠️ **Deprecated.** Hotline gets no further updates and none of my mods use it anymore.
> For a phone app or your own mod UI, use [Sideload](https://www.nexusmods.com/schedule1/mods/2360). [Snitch](https://www.nexusmods.com/schedule1/mods/2222) draws its own overlay with it.

> 🛟 **Need help or found a bug?** Get support at [support.doodesch.de/hotline](https://support.doodesch.de/hotline).

> 🕕 **Updates on Thunderstore:** To avoid flooding Thunderstore with small releases, I upload there at most once a day, so it can be a bit behind. If you want the newest version right away, get it from [Nexus Mods](https://www.nexusmods.com/schedule1/mods/2239) or [GitHub](https://github.com/DooDesch-Mods/ScheduleOne-Hotline/releases/latest).

> **One overlay and one key for every mod's HUD.** Press F6 to open a single in-game overlay where every mod
> gets a clean, draggable panel - buttons, toggles, readouts, logs. Hotline even auto-catches mods that grab
> function keys (F1-F12) and turns them into clickable buttons, so two mods stop fighting over the same key.

![Version](https://img.shields.io/badge/version-1.4.0-blue)
![Game](https://img.shields.io/badge/game-Schedule%20I-purple)
![MelonLoader](https://img.shields.io/badge/MelonLoader-0.7.3+-green)
![Type](https://img.shields.io/badge/type-framework-orange)
[![Discord](https://mods.doodesch.de/img/badge.svg)](https://mods.doodesch.de) [![Polyfill](https://polyfill.doomods.com/badge/hotline.svg)](https://polyfill.doomods.com/mod/hotline)

[![MLVScan Hotline.dll](https://mlvscan.com/attestations/att_E81L-aIJLBn4C4tG0EqeWsjF/badge.svg)](https://mlvscan.com/attestations/att_E81L-aIJLBn4C4tG0EqeWsjF)

## Features

- **One overlay, one key.** Press **F6** for a single in-game overlay; every mod that registers gets its own
  toggleable, movable, resizable window. No more a different hotkey per mod.
- **Ready-made panels.** A registering mod gets text readouts, images (e.g. a QR code), action buttons, on/off toggles and a log
  channel for free - Hotline draws them.
- **Auto-catch raw hotkeys.** Hotline detects mods that poll function keys (F1-F12) and adds each as a button
  in that mod's panel, attributed to the right mod automatically.
- **Optional full takeover.** Turn it on and a physical function-key press opens Hotline on that mod's panel
  instead of reaching the mod, so two mods can never collide on a key.
- **A real framework.** A zero-overhead no-op-when-absent modder API, so mods can adopt it with no hard
  dependency.

## Requirements

- **Schedule I** (IL2CPP) with **MelonLoader 0.7.3+**.

Hotline has no other hard dependency - it does not use S1API.

## Usage

Enter a save and press **F6** to open or close the overlay. The Overview lists every mod's panel - click one
to open its window; drag by the title bar, resize from the corner. `hotline help` lists the full console.

## Settings

`Enabled`, `MasterHotkey` (F6), `InterceptFunctionKeys` (on), `SuppressRawFunctionKeys` (off, full takeover),
`HudFontSize` (12). Editable in `UserData/MelonPreferences.cfg` under
`Hotline_01_Main`.

## Community

[![DooDesch Mods on Discord](https://mods.doodesch.de/img/card.svg)](https://mods.doodesch.de)

Join the DooDesch Mods Discord: update pings, polls on what comes next, and playtests of new mods.

## License

DooDesch API License - build on the API, do not copy the code. See [LICENSE.md](https://github.com/DooDesch-Mods/ScheduleOne-Hotline/blob/main/LICENSE.md).
