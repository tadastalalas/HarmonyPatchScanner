# Harmony Patch Scanner

A tool for Mount & Blade II: Bannerlord, for mod authors and for players with a long mod list. It finds the Harmony patches of all loaded mods and writes readable reports: which mods change the same game methods, in what order their patches run, and what gets in the way of what.

It only reads and changes nothing in the game. It saves nothing, so it can be added or removed anytime.

- **Download:** [Nexus Mods](https://www.nexusmods.com/mountandblade2bannerlord/mods/9179)
- **Game version:** 1.5.8
- **Required:** [Harmony](https://www.nexusmods.com/mountandblade2bannerlord/mods/2006) 2.4.3 or newer
- **Optional:** [Mod Configuration Menu](https://www.nexusmods.com/mountandblade2bannerlord/mods/612), for the scan buttons and the settings in game. Without it, use the console commands `hps.scan_all`, `hps.find_conflicts` and `hps.scan_module <module id>`

## Features

All features are described on the [Nexus page](https://www.nexusmods.com/mountandblade2bannerlord/mods/9179).

## Building

Create a file `supported-game-versions.txt` one folder above this one, with the single line `v1.5.8`. Then:

```
dotnet build HarmonyPatchScanner.csproj -c Release
```

## License

MIT, see [LICENSE.txt](_Module/LICENSE.txt).
