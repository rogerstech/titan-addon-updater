# Titan Addon Updater

A tiny portable Windows app that installs or updates the Titan addons for WoW: Forever.

It downloads the latest `WoW-Forever-Addons.zip` from the public
[wow-forever-addons](https://github.com/rogerstech/wow-forever-addons/releases/latest) release,
copies every `Titan*` folder into your AddOns folder (overwriting the old ones) and deletes the zip.

**[Download TitanAddonUpdater.exe](https://github.com/rogerstech/titan-addon-updater/releases/latest/download/TitanAddonUpdater.exe)**
· the addons themselves: [rogerstech/wow-forever-addons](https://github.com/rogerstech/wow-forever-addons)

## Use

1. Put `TitanAddonUpdater.exe` anywhere (desktop, a tools folder). Nothing to install.
2. Run it (it asks for admin, because the default game folder is under Program Files). The exe
   isn't code-signed, so Windows SmartScreen may say "Windows protected your PC": click
   **More info**, then **Run anyway**.
3. Check the AddOns folder. The default is
   `C:\Program Files (x86)\World of Warcraft\_forever_\Interface\AddOns`.
   Use **Browse...** if your game is installed somewhere else. The path is remembered in
   `TitanAddonUpdater.txt` next to the exe.
4. Click **Update addons**. If the game is running, type `/reload`.

Your addon settings live in the game's `WTF` folder and are not touched.

## Build

Needs Linux with dotnet-sdk 8+ (TitanApp has it): `./build.sh` → `dist/TitanAddonUpdater.exe`.
Requires .NET Framework 4.8 on Windows, which every Windows 10 (1903+) and 11 PC already has.
