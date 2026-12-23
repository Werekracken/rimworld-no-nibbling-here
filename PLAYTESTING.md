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

## 4. Set up a test map

To test an existing save, use a copy of one made without the mod.

1. Start a new colony, or load a save. Make two growing zones side by side, at least 5×5 each, in the open. Turn **Allow nibbling** on in one and leave it off in the other.
2. Fill them with crops: open **Debug actions**, search for "spawn", choose **Spawn thing**, pick `Plant_Corn` or `Plant_Haygrass`, and click cells in both zones. Then use **Grow plant to maturity** on them, because animals only eat plants that are nearly grown.
3. Get some animals: **Spawn pawn** in Debug actions, then **Tame animal**. Useful ones:
   - a **hare**: eats growing plants and doesn't need a pen
   - a **labrador**: doesn't eat growing plants, so it's good for testing food on the ground
4. To make an animal eat right away: open **Debug actions**, search for **Nibble now** (under "No Nibbling Here"), and click the animal.
   - It makes the animal hungry, runs the same search a hungry animal would, sends it to eat, and says what it chose. If there's nothing it can eat, it says so.
   - To keep the action handy, pin it: click the pin beside it in the debug actions list, then turn on the **dev palette** from the debug toolbar.
   - The animal takes the closest food it's allowed, including wild grass. If it's standing in a zone with nibbling off, it leaves the zone to eat.

## 5. What to check

The automated tests can't check what happens in the game, so these cover the main behavior. Watch for red errors in the log as you go.

- [ ] **Zones:** in a save made without the mod, the growing zones have **Allow nibbling** on. A new zone has it off.
- [ ] **Crops:** use **Nibble now** on a hare in the zone with nibbling off. It leaves to eat somewhere else. Turn nibbling on, and it eats there.
- [ ] **Food on the ground:** drop some corn in the zone with nibbling off. **Nibble now** on a labrador never picks it. Turn nibbling on, and it does.
- [ ] **Already eating:** turn nibbling off while an animal is eating in the zone. It stops.
- [ ] **Pen numbers:** put a growing zone inside a pen and select the pen marker. **Nutrition growth** drops when you turn nibbling off in the zone, and comes back when you turn it on.
- [ ] **Saving:** save and load. Every zone keeps its setting.

## Iterating

1. Close RimWorld. Code and XML are only read at startup.
2. Rebuild: `dotnet build Source\NoNibblingHere -c Release`. Without this, changes to text and XML show up in the game, but changes to C# code don't.
3. Start RimWorld again. The links mean it picks up the new build automatically.

Tip: save your test map with the name `autostart`. With Development mode on, RimWorld loads that save by itself at launch, so you skip the main menu.

## Reporting problems

The most useful things to send back:
- what you did and what happened
- the full log. Copy it from the in-game log window, or use this file, which is rewritten every launch: `%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Logs\Player.log`
