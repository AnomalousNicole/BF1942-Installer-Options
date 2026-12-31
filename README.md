# BF1942-Installer-Options

**Battlefield 1942 Options**: the app that [BF1942-Installer](https://github.com/AnomalousNicole/BF1942-Installer) installs next to the game, so players can turn the fixes and extras on or off after install, without the setup file.

This repository is the app's source. BF1942-Installer includes it as a git submodule at `installer\BF1942Options`, and its `build.ps1` builds the app into every installer. To build an installer, start from **[BF1942-Installer](https://github.com/AnomalousNicole/BF1942-Installer)**.

It also works **on its own**, with Battlefield 1942 folders that BF1942-Installer did not install: `build.ps1 -Standalone` in BF1942-Installer builds `BF1942-Options-Standalone.zip`, the app with every fix and extra it switches and the separate programs' installers for the **Programs/Extras** tab, which installs and removes them in any game folder. See [On its own](#on-its-own).

![Battlefield 1942 Options, Fixes tab: the graphics fix, game fixes, master server patch, display options and DirectPlay, with Play, Open game folder and the two guides on the left](docs/screenshot.png)

![The BF42++ Settings tab: HUD, chat and console, 3D map markers, controls, performance, and graphics and files](docs/screenshot-bf42pp.png)

![The Programs/Extras tab: the player name, CD key and extras, then the DirectX runtime, Battlefield Rich Presence, the Visual C++ Redistributable, DataField42 and PunkBuster, each with what is installed now and its buttons](docs/screenshot-programs-installed.png)

---

## What it does

One window, in a Battlefield 1942 theme, with three tabs, in this order: **Fixes**, [**Programs/Extras**](#the-programsextras-tab) and **BF42++ Settings**. **Fixes** has the graphics fix, game fixes, master server patch, display options and DirectPlay; **Programs/Extras** has the player name, CD key and extras (the Battle of Britain siren and the Compatibility Profile), then the programs. Together they have every option the installer can switch. Every card is always shown; an option that can't be used right now is greyed out:

| Option | What it changes |
|---|---|
| Graphics fix | The latest DXVK the installer came with (3.x), DXVK 2.7.1 (for graphics cards whose driver can't run 3.x, such as the AMD Radeon RX 400/500 and RX Vega), dgVoodoo2 or **None**, which removes the fix so the game uses its own Direct3D 8. **Check my graphics card** runs the same Vulkan check as Setup (`VulkanCheck.exe --dxvk2`: exit code 0 = DXVK, 10 = DXVK 2.7.1, 1 = dgVoodoo2; anything else, or no answer within 30 seconds, counts as failed) and picks the right one. In a library from before DXVK 3.x (no `DXVK2` folder, its DXVK is 2.7.1) a card that can only run DXVK 2.7.1 gets that DXVK; a standalone copy uses its own `VulkanCheck.exe` when that is newer than the game folder's. A fix whose files are missing from the library (an antivirus can remove them) can't be picked, so the game keeps the one it has. Switching swaps the DLLs; `dxvk.conf` and `dgVoodoo.conf` stay in the folder with the player's settings (each fix reads only its own; both DXVK versions read `dxvk.conf`). Picking either DXVK adds an option a newer `dxvk.conf` sets (today `dxvk.enableDescriptorHeap = False`) to the end of the player's older one, with its comment, when the file doesn't name it anywhere; nothing else in it changes. DXVK 2.7.1 is in the library's `DXVK2` folder; a library without one (an older Setup or standalone copy) shows it as not included. Apply writes the fix it applied to the library's `RendererChoice.txt`, so running Setup again keeps a DXVK 2.7.1 the player picked |
| DirectPlay | Whether this Windows feature is on (from `Get-WindowsOptionalFeature`, which takes a few seconds). **Turn on** acts at once, with DISM, and is only enabled while the feature is off or its state can't be read. There is no way to turn it off here, as other games use it |
| BF42++ and 3D positional audio | Each on or off on its own. With BF42++ on, DSOAL sits behind BF42++'s `dsound.dll` as `dsound_next.dll`; without it, DSOAL is `dsound.dll`. With 3D audio off, every Apply also turns the game's **Hardware acceleration** sound option off (`game.setHardware 0` in every `Sound*.con` of `Mods\bf1942\Settings` and its profiles): Windows has no hardware sound buffers, only DSOAL gives the game some |
| Font size | One of the `Font.rfa` files the installer ships |
| Higher resolution UI, Battle of Britain siren | The modified or the original `menu.rfa` / `Battle_of_Britain.rfa` |
| Borderless1942 | Its exe, a desktop shortcut and windowed mode in `VideoDefault.con` |
| Compatibility Profile | Registers or removes `BF1942.sdb` with `sdbinst` |
| Skip the intro videos | `+restart 1` on the desktop shortcuts |
| Resolution | **Use my screen's resolution** sets every `Video*.con` to the main screen |
| Player name | **Use this name** works like Setup's *Set your player name* in BF1942-Installer: it copies the profile the game starts with to `Settings\Profiles\<name>` (spaces and characters a folder name can't have become `_`), sets the name in it and makes it the one the game starts with. Before the game's first start there is no `Custom` yet, so the copy is of `Profiles\Default`. Any file the game runs from a profile that the new or existing profile is missing (`SinglePlayerSettings.con`, `Sound.con`, `GeneralOptions.con`, `Video.con`, `VideoCustom.con`, `Controls\*.con`) is added from `Profiles\Default`, else from the game's template in `Settings\Default`; without them the game makes up its sound settings and crashes when a map has loaded. A profile without `SinglePlayerSettings.con`, as an older Setup or app made, also gets a new `Sound.con` |
| CD key | **Generate a CD key**, only when no valid key, or a public one shared online, is registered, and the installer allows it (`generateSerial`) |
| Master server patch | Whether every file of Henk's patch for master.bf1942.org (`BF1942.exe` and its files in `Mods`, which make the game's online server list work again) is in the game folder. Each file is checked against the SHA-256 listed in `MasterServerPatch.cs` (not read from the library, so a library copy an antivirus removed or damaged is noticed); one that is absent or different counts as missing, and an expansion folder the game doesn't have needs no `Mod.dll`. The card says *Installed.*, *Missing: <file> and N more.*, *Its files are missing from Options.* or *Not checked: no game folder yet.* **Reinstall** acts at once (no Apply), is only enabled while something is missing, and copies from the library's `Master server patch` folder (or a standalone copy's own `Library`), only when that copy matches the hashes itself. The game folder's own files it replaces go to `Options\Backup` first, like Apply. The card stays usable while the rest of the folder can't be read, so it also puts back a missing `BF1942.exe` (the error message then says to click Reinstall). DataField42 patches `BF1942.exe`: an exe that is the patch's apart from DataField42's bytes counts as installed, a reinstalled exe gets DataField42's patch again while DataField42 is installed, and DataField42's saved copy of the exe from before its patch is replaced with the patch's, so removing DataField42 doesn't undo it. While DataField42 is installed in the game folder and `BF1942.exe` has its patch, **Reinstall** stays off (the card adds *Remove DataField42 to reinstall.*), whatever else is missing. Installing or removing DataField42 on the Programs/Extras tab checks the card again. The card is below the graphics fix card |

**BF42++ Settings** has BF42++'s own settings from `bf42++.ini`, in cards: HUD, chat and console, 3D map markers, controls, performance, and graphics and files (screenshot format, round replays, unpacked game files). Each is a switch, a list or a text box, and the buddy colours are swatches in the order BF42++ hands them out: **+** adds one from a palette (or any colour with **Other colour...**), and clicking a swatch moves it or takes it out. Pointing at a setting's name shows what it does and BF42++'s default. The list, with BF42++'s defaults and ranges, is in `BF42ppSettings.cs`; it follows [Casqade/bf42plusplus](https://github.com/Casqade/bf42plusplus) (BF42++ by uuuzbf, Casqade and sila-skandia). Apply writes only the settings that changed, each in place of its own line, so the file's comments, buddy colours and ignore list stay. A colour or number BF42++ wouldn't take keeps Apply off until it is fixed. When the game folder has no `bf42++.ini`, the tab shows the library's copy, which Apply puts there.

The left side has **Play**, **Join** (when the installer has a server shortcut), **Join our Discord** (when it has a Discord invite), **Open game folder**, the **Troubleshooting guide** and the **BF1942 Options guide** (each only when its PDF, `Battlefield 1942 Troubleshooting.pdf` or `Battlefield 1942 Options.pdf`, is in the game's `manual` folder), and the game folder with **Browse...** to pick another one. With Borderless1942 on, **Play** and **Join** start the game through it, like its desktop shortcut. The app runs as administrator, but it starts the game, folders and links as the signed-in user.

## How it works

- **The library.** Setup keeps a copy of every fix the app can switch, the master server patch (`Master server patch`, with the game's folder layout), plus the game's original files that the extras replace, in `{app}\Options`, and the separate programs' installers in `{app}\Options\Programs` (whatever was picked). It installs the app in `{app}\Options\App`.
- **The game folder.** Below the folder's path on the left, **Browse...** picks another Battlefield 1942 folder. It must have `BF1942.exe` in it, and the app then uses the library in its `Options` folder. A folder with a library is remembered in the state key (`GameFolder`) and opens the next time. Without a remembered folder, the app opens the folder it is installed in, or else the one in the game's registry entry (`GAMEDIR`, which Setup writes too), whichever has `BF1942.exe`. So a copy of the app downloaded on its own, from this repository's Releases, finds the game, or can be pointed at it.
- **On its own.** A standalone copy (see below) has the library next to the exe, in `Library`. A game folder without a library then gets a **Set up** button instead of an error. See [On its own](#on-its-own).
- **Every tab fits.** The window is sized for the tab that needs the most room, and the cards on every tab end on the same line, so switching tabs never scrolls.
- **What is on** is read from the game folder every time: a file counts as on when it is identical (SHA-256) to its copy in the library. Extras that the installer was built without have no copy, and show as *Not included in this installer* (Borderless1942 on 32-bit Windows as *Only available on 64-bit Windows*); a font size without a copy is greyed out in the list.
- **`options.json`** next to the exe tells the app what the installer was built with. BF1942-Installer's `build.ps1` writes it from `config.json`:

  | Key | Meaning |
  |---|---|
  | `stateKey` | The registry key Setup keeps its state in (`registryStateKey`), under `HKLM\SOFTWARE\WOW6432Node` on 64-bit Windows (`HKLM\SOFTWARE` on 32-bit) |
  | `generateSerial` | Whether **Generate a CD key** can be used (`generateSerial`); the CD key card is shown either way |
  | `serverShortcut`, `serverAddress` | The server shortcut's name and `ip:port`, for **Join** (`serverShortcutName`, `serverAddress`) |
  | `discordUrl` | An invite for **Join our Discord** (`discordUrl`) |
  | `separatePrograms` | The separate programs the installer can add (DataField42, Battlefield Rich Presence, PunkBuster: the ones the build includes), named in the note at the bottom. An empty list hides the note |

- **`versions.json`** in the library has the BF42++, DXVK, DXVK 2.7.1 and dgVoodoo2 versions the app shows next to each fix. A library from an older Setup has none, and the versions come from the state key (`VerBF42PP`, `VerDXVK`, `VerDXVK2`, `VerDgVoodoo2`).

- **`cover.bmp`** next to the exe, when there is one, is shown at the top of the left side. `build.ps1` copies your largest `branding\WizardImage*.bmp`; without it the side shows the game's name.
- **The player's own files are kept.** Before Apply replaces or removes a file in the game folder that is none of the library's copies (a `d3d8.dll` or `dsound.dll` from another fix or mod, a font of their own, ...), it copies it to `Options\Backup`, at the same path, and the message after Apply names it. A second file of the player's own by that name gets the time in its name.
- **Administrator rights.** The manifest asks for them, because the app writes to the game folder and `HKLM`, and runs `sdbinst`. Every change is logged to `{app}\Options\Options.log`.

## On its own

`.\build.ps1 -Standalone` in BF1942-Installer writes `output\BF1942-Options-Standalone.zip`: the app, with an `options.json` that uses a state key of its own (`SOFTWARE\BF1942 Options`), and the library Setup would keep in the game folder in `Library` next to the exe. The app counts as standalone when `Library\BF42++` is there.

![A standalone copy opened on a game folder without a library: the fixes are greyed out and the message at the bottom offers Set up](docs/screenshot-setup.png)

1. Players extract the zip anywhere and run `BF1942 Options.exe`. It opens the folder from the game's registry entry or the one it was extracted in, or they click **Browse...**.
2. In a folder without an `Options` library, **Set up** copies `Library` to `Options` in the game folder. `Options\Originals` gets the folder's own `menu.rfa` and `Battle_of_Britain.rfa`, unless they are the modified ones already (then the library's originals are used, when the build had a game folder). The game itself doesn't change.
3. From then on the folder works like one Setup installed: the switches show what is on, and **Apply** changes it. Files that are neither fix, like another `d3d8.dll`, show as *neither DXVK nor dgVoodoo2* until a fix is picked. Every file of the folder's own that Apply replaces or removes (DLLs, `Font.rfa`, ...) is kept in `Options\Backup` first.

A folder set up with an earlier standalone copy keeps the fixes and installers it got then. A newer copy opened on it compares:

- the BF42++, DXVK, DXVK 2.7.1 (`VerDXVK2`), dgVoodoo2 and Borderless1942 versions in its `Library\versions.json` with the folder's `Options\versions.json`. A fix counts when this copy's version is higher and its files differ. Borderless1942's version is only recorded since 30 November 2026, so for a folder without one, a Borderless1942 that differs counts as newer.
- the DataField42 and Battlefield Rich Presence installers in its `Library\Programs\programs.json` with the folder's `Options\Programs\programs.json`: a higher version, or one the folder doesn't have. Punkbuster42 has no version and is left as it is.

The message at the bottom then names them, with an **Update** button. Update copies those fixes' files to `Options`, and to the game folder for a fix that is on (its file there is the library's copy), so it stays on. Settings files (`dgVoodoo.conf`, `bf42++.ini`) are only copied where there are none, in the library and the game folder alike. The new installers go in `Options\Programs` in place of the older ones, and the Programs/Extras tab uses them from then on. `versions.json` and `programs.json` get the new versions. `VulkanCheck.exe` (Check my graphics card, released from [AnomalousNicole/VulkanCheck](https://github.com/AnomalousNicole/VulkanCheck)) counts too, by the file version in its properties: a higher one replaces the folder's copy, and a copy from before 1.2 has none, so it counts as older. Nothing is offered when the folder's version is the same or higher, or can't be read (a folder without `versions.json`, from an installer that keeps the versions in its own state key), so an older copy never replaces a newer release. Update compares with the folder's own `versions.json` only, not the state key (which every folder of that installer on the PC shares). A folder without DXVK 2.7.1 gets it whatever version it names (it is added before DXVK). A game folder whose `d3d8.dll` is DXVK 2.x gets DXVK 3.x only when **Check my graphics card**'s check says the PC can run it; otherwise its files stay, are DXVK 2.7.1 from then on, and the message after Update says so. DXVK 3.x is the latest release at build time; DXVK 2.7.1 is pinned. Update needs the game closed, and changes that aren't applied yet first.

An extra that is on already in a folder with no original to go back to (for example a folder that already has the higher resolution `menu.rfa`) shows as on, with a note that it can't be switched. To undo the set up, switch the fixes off, copy back what you want from `Options\Backup`, and delete `Options` in the game folder.

## The Programs/Extras tab

The second tab, **Programs/Extras**, has the player name, CD key and extras cards first (the extras change on Apply, like the Fixes tab; **Use this name** and **Generate** act at once), then a card for each of the other things Setup's components page offers, with what is installed now and **Install** (or **Repair**, **Update**) and **Remove**. DataField42, Battlefield Rich Presence and PunkBuster can be installed and removed at any time, also when they weren't picked during install, in any game folder with a library: their installers are in its `Options\Programs`, which Setup installs and **Set up** copies (from a standalone copy's `Library\Programs`). Microsoft's runtimes (DirectX, Visual C++ and the .NET 8 Desktop Runtime that Battlefield Rich Presence needs) come with no copy of the app: it downloads each one from Microsoft when it installs it, so it is always the newest, the same downloads the BF1942-Installer build makes: DirectX June 2010 from download.microsoft.com, checked against its SHA-256; the newest Visual C++ Redistributable from aka.ms, which must have a valid Authenticode signature from Microsoft Corporation; and, when Battlefield Rich Presence is installed, the newest .NET 8 Desktop Runtime from Microsoft's release list, checked against the SHA-512 it gives. Each download goes in its own folder in `%TEMP%`, deleted afterwards. The library's `Programs` has a `programs.json` naming each installer's file and version. `Programs.cs` does what Setup and its uninstaller do (`installer\BF1942-Installer.iss` in BF1942-Installer), and logs it to `Options.log`:

![The Programs/Extras tab of a standalone copy: the player name, CD key and extras, then the DirectX runtime, Battlefield Rich Presence, the Visual C++ Redistributable, DataField42 and PunkBuster, each with what is installed now and its buttons](docs/screenshot-programs.png)

| Program | Install | Remove |
|---|---|---|
| DirectX End-User Runtime (June 2010) | `DXSETUP.exe /silent`, when one of its DLLs is missing from `SysWOW64` | None: other games use it, and it has no uninstaller |
| Visual C++ Redistributable (x86) | `/install` when it is missing, `/repair` when it is registered but `msvcp140.dll` or `vcruntime140.dll` is gone | None: other programs use it |
| DataField42 (64-bit Windows) | Its installer, into this game folder, then closes the DataField42 it starts as administrator. It can be in one game folder per PC | Its uninstaller; then `BF1942.exe` as it was before DataField42 patched it (kept in `Options\Backup\Before DataField42` when the app installed it; otherwise DataField42's patch is taken out byte for byte, when `BF1942.exe` has all of it) and DataField42's settings folder |
| Battlefield Rich Presence (64-bit Windows) | The .NET 8 Desktop Runtime when it is missing (downloaded from Microsoft, and its SHA-512 checked), then the MSI | `msiexec /x`; .NET 8 stays, as other programs use it |
| PunkBuster | Punkbuster42, which opens its own windows, in this game folder; waits for the PunkBuster Services window to close | `pb`, `pbsvc.exe` and BF1942's PunkBuster entry in Apps, and the PunkBuster Services when no other game uses them (looked for like Setup's uninstaller does: Apps, EA's registry keys, the usual game folders and every Steam library) |

Each button acts at once and needs every copy of the game closed. A separate program whose installer the library doesn't have shows *Not included in this download* in a standalone copy, and in the copy Setup installs that running the installer again adds it (a library from an older Setup has no `Programs`), or *Not included in this installer* when the build left it out.

## Building

`build.ps1` in BF1942-Installer does this for you. By hand:

```powershell
dotnet publish BF1942Options.csproj -c Release -o publish -p:GameIcon="C:\path\to\Battlefield 1942\bf1942.ico"
```

- Needs the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) (`winget install --id Microsoft.DotNet.SDK.11 --exact`).
- WinUI 3 (Windows App SDK), 32-bit, self-contained and trimmed: players need no .NET or Windows App SDK, and it runs on Windows 10 version 1809 or later and Windows 11. The folder is about 70 MB.
- `GameIcon` is optional; it sets the exe and window icon to the game's.

## License

MIT - see [LICENSE](LICENSE). The published app includes the .NET runtime and the Windows App SDK (both MIT, by Microsoft).
