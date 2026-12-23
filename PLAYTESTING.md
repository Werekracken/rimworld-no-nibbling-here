# Playtesting No Nibbling Here locally

This guide assumes no RimWorld modding experience. Steps 1–3 happen only once. After that, each round of testing is just the "Iterating" loop at the end.

Paths assume the default Steam install: `C:\Program Files (x86)\Steam\steamapps\common\RimWorld`.

## 1. Build the mod

From the repository folder, in PowerShell:

```powershell
dotnet build Source\NoNibblingHere -c Release
```

This compiles the C# code to `1.7\Assemblies\NoNibblingHere.dll`. RimWorld loads every DLL in that folder. You need the .NET SDK 10 or newer.

**RimWorld must be closed when you build.** While RimWorld is running, it locks the DLL and the build fails with a "file is being used" error.

## 2. Link the mod into RimWorld's Mods folder (once)

RimWorld finds local mods in its `Mods` folder. Rather than copying files after every build, link them, so RimWorld always sees the latest files the next time it starts. Changes to C# code still need a build first. Linking doesn't need administrator rights. From the repository folder:

```powershell
powershell -ExecutionPolicy Bypass -File ./Tools/LinkMod.ps1
```

It makes `Publish\NoNibblingHere` in the repository, a folder of links to only the files that get published (`About`, `1.7`, `Languages`, and `LICENSE`), and points `Mods\NoNibblingHere` at it. RimWorld's Workshop uploader uploads everything in the mod's folder, so linking the whole repository would publish `.git`, the tests, and build files that hold your local file paths.

Run it again if you add a new top-level folder to the mod (and add the folder to the script's list). If RimWorld is installed elsewhere, pass `-RimWorldDir "D:\Games\RimWorld"`.

To remove it later, delete only the link. This leaves the repository alone:

```powershell
(Get-Item "C:\Program Files (x86)\Steam\steamapps\common\RimWorld\Mods\NoNibblingHere").Delete()
```

Don't use `Remove-Item` for this. `Mods\NoNibblingHere` is a junction, and Windows PowerShell 5.1 can follow it and delete the files it points to. If a prompt says the item "has children", answer **No**.

## 3. Turn on Development mode and the mod (once)

1. Start RimWorld.
2. **Options → General → Development mode**: tick it. It adds a debug toolbar at the top of the screen and opens the log window automatically whenever an error happens.
3. **Mods** on the main menu: find **No Nibbling Here** in the inactive list (its icon is a goat) and activate it. It must load **after Harmony**. Click **Auto-sort** if the list complains.
4. Close the Mods window. RimWorld restarts to load the mod.

The mod writes nothing to the log when all is well.

## 4. Test it

Watch for red errors in the log as you go. The quickest way to see the mod work:

1. Pause the game. Open **Debug actions**, choose **Tame animal**, and click a wild animal that eats plants.
2. Lay down a large growing zone under the animal. New zones start with nibbling off.
3. Open **Debug actions** again, search for **Nibble now** (under "No Nibbling Here"), and click the animal. This makes it hungry, sends it to eat, and says what it chose.
4. Unpause. The animal runs out of the zone to eat.

Then check the rest:

- [ ] **Allowing nibbling:** turn on **Allow nibbling** in the zone. **Nibble now** on an animal standing among grown plants there lets it eat in the zone.
- [ ] **Already eating:** turn nibbling off while an animal is eating in the zone. It stops.
- [ ] **Food on the ground:** with nibbling off, drop some corn in the zone (**Spawn thing** in Debug actions). **Nibble now** never picks it.
- [ ] **Pen numbers:** put a growing zone inside a pen and select the pen marker. **Nutrition growth** is lower with nibbling off than on. The numbers only update while the game is running, so unpause after each change.
- [ ] **Saving:** save and load. Every zone keeps its setting.
- [ ] **Existing saves:** in a copy of a save made without the mod, the growing zones have **Allow nibbling** on.

## Iterating

1. Close RimWorld. Code and XML are only read at startup.
2. Rebuild: `dotnet build Source\NoNibblingHere -c Release`. Without this, changes to text and XML show up in the game, but changes to C# code don't.
3. Start RimWorld again. The links mean it picks up the new build automatically.

Tip: name a save `autostart`. With Development mode on, RimWorld loads that save by itself at launch, so you skip the main menu.

## Reporting problems

The most useful things to send back:
- what you did and what happened
- the full log. Copy it from the in-game log window, or use this file, which is rewritten every launch: `%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Logs\Player.log`
